using ArtemisBanking.Core.Application.ViewModels.Client;
using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Client;

public record GetProducts(string UserId) : IRequest<ClientHomeViewModel>;
public record GetDetails(string UserId, string Type, string Number) : IRequest<ProductDetails?>;
public record ProductDetails(string Title, IEnumerable<DetailRow> Rows);
public record DetailRow(DateTime Date, string Description, string Status, decimal Amount);

public sealed class ClientProducts(ISavingsAccountRepository accounts, ICreditCardRepository cards,
    ILoanRepository loans, ITransactionRepository transactions) :
    IRequestHandler<GetProducts, ClientHomeViewModel>, IRequestHandler<GetDetails, ProductDetails?>
{
    public async Task<ClientHomeViewModel> Handle(GetProducts request, CancellationToken token)
    {
        var user = request.UserId;
        return new ClientHomeViewModel
        {
            Accounts = (await accounts.GetByUserAsync(user)).OrderByDescending(x => x.EsPrincipal)
                .ThenByDescending(x => x.Balance)
                .Select(x => new SavingsAccountItem(x.NumeroCuenta, x.Balance, x.Estado.ToString(), x.EsPrincipal)),
            Cards = (await cards.GetByUserAsync(user)).Select(x => new CreditCardItem(
                x.Numero, x.Limite, x.MontoAdeudado, x.Estado.ToString(), x.FechaExpiracion)),
            Loans = (await loans.GetByUserAsync(user)).Select(x => new LoanItem(
                x.Numero, x.MontoCapital, x.InteresAnual, x.PlazoMeses, x.Estado.ToString()))
        };
    }

    public async Task<ProductDetails?> Handle(GetDetails query, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(query.UserId) || string.IsNullOrWhiteSpace(query.Number)) return null;
        switch (query.Type)
        {
            case "account":
                var account = await accounts.GetByNumberAsync(query.Number);
                if (account?.UserId != query.UserId || account.Estado != AccountStatus.Activa) return null;
                var rows = await transactions.GetByAccountIdAsync(account.Id);
                return new($"Movimientos de la cuenta {account.NumeroCuenta}", rows.Select(t =>
                    new DetailRow(t.Fecha, $"{t.Origen} → {t.Beneficiario}", $"{t.Tipo} · {t.Estado}",
                        t.Tipo == TransactionType.Debito ? -t.Monto : t.Monto)));
            case "card":
                var card = await cards.GetByNumberAsync(query.Number);
                if (card?.ClienteId != query.UserId || card.Estado != CreditCardStatus.Activa) return null;
                return new($"Consumos de la tarjeta •••• {card.Numero[^4..]}", card.Consumos
                    .OrderByDescending(c => c.Fecha).Select(c =>
                        new DetailRow(c.Fecha, c.ComercioNombreOAvance, c.Estado.ToString(), c.Monto)));
            case "loan":
                var loan = await loans.GetByNumberAsync(query.Number);
                if (loan?.ClienteId != query.UserId || loan.Estado != LoanStatus.Activo) return null;
                return new($"Amortización del préstamo {loan.Numero}", loan.Cuotas.OrderBy(x => x.NumeroCuota)
                    .Select(x => new DetailRow(x.FechaPagoProgramada,
                        $"Cuota {x.NumeroCuota} · Abonado RD$ {x.MontoPagadoAcumulado:N2}",
                        x.Pagada ? $"Pagada el {x.FechaPagoReal:dd/MM/yyyy}" : x.Atrasada ? "Atrasada" : "Pendiente",
                        x.ValorCuota)));
            default: return null;
        }
    }
}
