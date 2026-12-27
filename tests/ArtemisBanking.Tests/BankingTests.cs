using ArtemisBanking.Core.Application;
using ArtemisBanking.Core.Application.Features.Client;
using ArtemisBanking.Core.Application.Features.Loans.Commands.Pay;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.Transfer;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Infrastructure.Identity;
using ArtemisBanking.Infrastructure.Identity.Contexts;
using ArtemisBanking.Infrastructure.Identity.Entities;
using ArtemisBanking.Infrastructure.Persistence;
using ArtemisBanking.Infrastructure.Persistence.Contexts;
using ArtemisBanking.Infrastructure.Shared;
using ControlOfTheDelayIndicator;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ArtemisBanking.Tests;

public sealed class BankingTests : IAsyncLifetime
{
    private readonly ServiceProvider services;
    private readonly IServiceScope scope;
    private readonly AppDbContext db;
    private readonly IMediator bus;
    private readonly Operator client = new("alice");
    private readonly FailingMail mail = new();
    private const string Source = "100000001", Destination = "200000001";
    private const string LoanNumber = "900000001";

    public BankingTests()
    {
        // Siempre se usa una base nueva de LocalDB. Nunca se lee la conexión de la aplicación.
        var server = Environment.GetEnvironmentVariable("ARTEMIS_TEST_INSTANCE") ?? "MSSQLLocalDB";
        if (!System.Text.RegularExpressions.Regex.IsMatch(server, @"^[a-zA-Z0-9_]+$"))
            throw new ArgumentException("Instancia LocalDB no válida");
        var connection = $@"Server=(localdb)\{server};Database=ArtemisTest_{Guid.NewGuid():N};Integrated Security=true;TrustServerCertificate=True";
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = connection
        }).Build();
        var collection = new ServiceCollection();
        collection.AddLogging();
        collection.AddCoreApplication();
        collection.AddIdentityInfrastructure(config);
        collection.AddPersistenceInfrastructure(config);
        collection.AddSharedInfrastructure(config);
        collection.AddSingleton<IEmailService>(mail);
        services = collection.BuildServiceProvider(validateScopes: true);
        scope = services.CreateScope();
        db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        bus = scope.ServiceProvider.GetRequiredService<IMediator>();
    }

    public async ValueTask InitializeAsync()
    {
        await db.Database.MigrateAsync();
        var identity = scope.ServiceProvider.GetRequiredService<IdentityContext>();
        await identity.Database.MigrateAsync();
        foreach (var id in new[] { "alice", "bob" })
            identity.Users.Add(new AppUser { Id = id, UserName = id, Email = $"{id}@example.test", Activo = true });
        await identity.SaveChangesAsync();
        db.SavingsAccounts.AddRange(
            new SavingsAccount { NumeroCuenta = Source, UserId = "alice", Balance = 1000 },
            new SavingsAccount { NumeroCuenta = Destination, UserId = "bob", Balance = 200 });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
    }

    public async ValueTask DisposeAsync()
    {
        try { await db.Database.EnsureDeletedAsync(); }
        finally { scope.Dispose(); await services.DisposeAsync(); }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task MailFailureDoesNotReverseOrRepeatTransfer(int failure)
    {
        mail.FailOn = failure;
        await bus.Send(new TransferBetweenAccountsWithEmailsCommand(Source, Destination, 12.35m, client), TestContext.Current.CancellationToken);
        db.ChangeTracker.Clear();
        Assert.Equal(2, mail.Attempts);
        Assert.Equal(987.65m, (await db.SavingsAccounts.SingleAsync(x => x.NumeroCuenta == Source, TestContext.Current.CancellationToken)).Balance);
        Assert.Equal(1200m, await db.SavingsAccounts.SumAsync(x => x.Balance, TestContext.Current.CancellationToken));
        var entries = await db.Transactions.ToListAsync(TestContext.Current.CancellationToken);
        Assert.Equal(2, entries.Count);
        Assert.Equal(0m, entries.Sum(x => x.Tipo == TransactionType.Credito ? x.Monto : -x.Monto));
    }

    [Fact]
    public async Task RejectedOperationsLeaveNoEntries()
    {
        foreach (var amount in new[] { 0m, -1m, .001m, 1000.01m })
            await Assert.ThrowsAsync<InvalidOperationException>(() => bus.Send(
                new TransferBetweenAccountsWithEmailsCommand(Source, Destination, amount, client), TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<InvalidOperationException>(() => bus.Send(
            new TransferBetweenAccountsCommand(Source, Destination, 10, client), TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<InvalidOperationException>(() => bus.Send(
            new TransferBetweenAccountsWithEmailsCommand(Destination, Source, 10, client), TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<InvalidOperationException>(() => bus.Send(
            new TransferBetweenAccountsCommand(Source, Source, 10, client), TestContext.Current.CancellationToken));
        Assert.Null(await bus.Send(new GetDetails("alice", "account", Destination), TestContext.Current.CancellationToken));
        var account = await db.SavingsAccounts.SingleAsync(x => x.NumeroCuenta == Destination, TestContext.Current.CancellationToken);
        account.Estado = AccountStatus.Cancelada;
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        await Assert.ThrowsAsync<InvalidOperationException>(() => bus.Send(
            new TransferBetweenAccountsWithEmailsCommand(Source, Destination, 10, client), TestContext.Current.CancellationToken));
        Assert.Empty(await db.Transactions.ToListAsync(TestContext.Current.CancellationToken));
        Assert.Equal(0, mail.Attempts);
    }

    [Fact]
    public async Task ConcurrentWriterCannotOverwriteBalanceOrLeavePartialHistory()
    {
        await db.SavingsAccounts.LoadAsync(TestContext.Current.CancellationToken);
        using var writer = services.CreateScope();
        var accounts = writer.ServiceProvider.GetRequiredService<IAccountService>();
        await accounts.TransferAsync(Source, Destination, 800, client, false);
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => bus.Send(
            new TransferBetweenAccountsWithEmailsCommand(Source, Destination, 700, client), TestContext.Current.CancellationToken));
        db.ChangeTracker.Clear();
        Assert.Equal(2, await db.Transactions.CountAsync(TestContext.Current.CancellationToken));
        Assert.Equal(200m, (await db.SavingsAccounts.SingleAsync(x => x.NumeroCuenta == Source, TestContext.Current.CancellationToken)).Balance);
        Assert.Equal(1200m, await db.SavingsAccounts.SumAsync(x => x.Balance, TestContext.Current.CancellationToken));
        Assert.Equal(0, mail.Attempts);
    }

    private async Task AddLoanAsync(DateTime now)
    {
        var loan = new Loan { ClienteId = "alice", Numero = LoanNumber, MontoCapital = 100, PlazoMeses = 2 };
        loan.Cuotas.Add(new LoanInstallment { NumeroCuota = 1, ValorCuota = 50, FechaPagoProgramada = now.AddDays(-1) });
        loan.Cuotas.Add(new LoanInstallment { NumeroCuota = 2, ValorCuota = 50, FechaPagoProgramada = now.AddDays(1) });
        db.Loans.Add(loan);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
    }

    [Theory]
    [InlineData(25, 975, 0)]
    [InlineData(75, 925, 1)]
    [InlineData(100, 900, 2)]
    [InlineData(150, 900, 2)]
    public async Task PaymentMatchesLedger(int sent, int expected, int installments)
    {
        await AddLoanAsync(DateTime.UtcNow);
        await bus.Send(new PayLoanFromSavingsCommand(Source, LoanNumber, sent, client), TestContext.Current.CancellationToken);
        db.ChangeTracker.Clear();
        var balance = (await db.SavingsAccounts.SingleAsync(x => x.NumeroCuenta == Source, TestContext.Current.CancellationToken)).Balance;
        Assert.Equal(expected, balance);
        var token = TestContext.Current.CancellationToken;
        var movements = await db.Transactions.ToListAsync(token);
        Assert.Equal(sent, Assert.Single(movements, x => x.Tipo == TransactionType.Debito).Monto);
        if (sent > 100)
            Assert.Equal(sent - 100m, Assert.Single(movements, x => x.Tipo == TransactionType.Credito).Monto);
        else
            Assert.DoesNotContain(movements, x => x.Tipo == TransactionType.Credito);
        Assert.Equal(1000m - balance, await db.LoanInstallments.SumAsync(x => x.MontoPagadoAcumulado, token));
        Assert.Equal(balance, 1000m + await db.Transactions.SumAsync(x =>
            x.Tipo == TransactionType.Credito ? x.Monto : -x.Monto, TestContext.Current.CancellationToken));
        Assert.Equal(installments, await db.LoanInstallments.CountAsync(x => x.Pagada, TestContext.Current.CancellationToken));
        Assert.Equal(installments == 2, (await db.Loans.SingleAsync(TestContext.Current.CancellationToken)).Estado == LoanStatus.Completado);
    }

    [Fact]
    public async Task LateFlagIsRepeatableAndIgnoresPaidInstallments()
    {
        var now = new DateTime(2026, 1, 15, 12, 0, 0, DateTimeKind.Utc);
        await AddLoanAsync(now);
        var timer = new FunctionControlOfTheDelayIndicator(NullLoggerFactory.Instance, db);
        Assert.Equal(1, await timer.MarkOverdueAsync(now));
        Assert.Equal(0, await timer.MarkOverdueAsync(now));
        await bus.Send(new PayLoanFromSavingsCommand(Source, LoanNumber, 50, client), TestContext.Current.CancellationToken);
        Assert.Equal(1, await timer.MarkOverdueAsync(now.AddDays(2)));
        Assert.False(await db.LoanInstallments.AnyAsync(x => x.Pagada && x.Atrasada, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ProductsAreFilteredBeforePagination()
    {
        var ct = TestContext.Current.CancellationToken;
        var yesterday = DateTime.UtcNow.AddDays(-1);
        db.CreditCards.Add(new CreditCard { Numero = "9000000000000001", ClienteId = "alice", CreatedAt = yesterday });
        db.Loans.Add(new Loan { Numero = LoanNumber, ClienteId = "alice", CreatedAt = yesterday });
        for (var i = 0; i < 201; i++)
        {
            db.CreditCards.Add(new CreditCard { Numero = $"{i:D16}", ClienteId = "bob" });
            db.Loans.Add(new Loan { Numero = $"{i:D9}", ClienteId = "bob" });
        }
        await db.SaveChangesAsync(ct);
        var products = await bus.Send(new GetProducts("alice"), ct);
        Assert.Equal("9000000000000001", Assert.Single(products.Cards).Number);
        Assert.Equal(LoanNumber, Assert.Single(products.Loans).Number);
        Assert.Null(await bus.Send(new GetDetails("bob", "loan", LoanNumber), ct));
    }

    [Fact]
    public async Task LoanConflictRollsBackInstallmentsAndRefund()
    {
        var ct = TestContext.Current.CancellationToken;
        await AddLoanAsync(DateTime.UtcNow);
        await db.SavingsAccounts.LoadAsync(ct);
        using var writer = services.CreateScope();
        await writer.ServiceProvider.GetRequiredService<IAccountService>().WithdrawAsync(Source, 1);
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() =>
            bus.Send(new PayLoanFromSavingsCommand(Source, LoanNumber, 150, client), ct));
        db.ChangeTracker.Clear();
        Assert.False(await db.LoanInstallments.AnyAsync(x => x.Pagada || x.MontoPagadoAcumulado != 0, ct));
        Assert.Single(await db.Transactions.ToListAsync(ct));
        Assert.Equal(999m, (await db.SavingsAccounts.SingleAsync(x => x.NumeroCuenta == Source, ct)).Balance);
    }

    [Fact]
    public void ScheduleRepaysThePrincipalToTheCent()
    {
        var service = scope.ServiceProvider.GetRequiredService<ILoanAmortizationService>();
        var date = new DateTime(2026, 1, 31, 12, 0, 0, DateTimeKind.Utc);
        var schedule = service.GenerateSchedule(1200, 12, 6, date);
        Assert.Equal(6, schedule.Count);
        Assert.Equal(28, schedule[0].FechaPagoProgramada.Day);
        var debt = 1200m;
        foreach (var installment in schedule)
            debt += decimal.Round(debt * .01m, 2, MidpointRounding.AwayFromZero) - installment.ValorCuota;
        Assert.Equal(0m, debt);
    }

    private sealed class FailingMail : IEmailService
    {
        public int FailOn { get; set; }
        public int Attempts { get; private set; }
        public Task SendAsync(string toEmail, string subject, string htmlBody)
        {
            if (++Attempts == FailOn) throw new System.Net.Mail.SmtpException("Fallo simulado");
            return Task.CompletedTask;
        }
    }
}
