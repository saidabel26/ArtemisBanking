using ArtemisBanking.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Infrastructure.Persistence.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSets
        public DbSet<SavingsAccount> SavingsAccounts => Set<SavingsAccount>();
        public DbSet<Transaction> Transactions => Set<Transaction>();
        public DbSet<Beneficiary> Beneficiaries => Set<Beneficiary>();
        public DbSet<Loan> Loans => Set<Loan>();
        public DbSet<LoanInstallment> LoanInstallments => Set<LoanInstallment>();
        public DbSet<CreditCard> CreditCards => Set<CreditCard>();
        public DbSet<CreditCardConsumption> CreditCardConsumptions => Set<CreditCardConsumption>();
        public DbSet<Commerce> Commerces => Set<Commerce>();
        public DbSet<PaymentLog> PaymentLogs => Set<PaymentLog>();
        public DbSet<TellerOperationLog> TellerOperationLogs => Set<TellerOperationLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<SavingsAccount>().Property(x => x.Balance).IsConcurrencyToken();
            modelBuilder.Entity<SavingsAccount>().Property(x => x.Estado).IsConcurrencyToken();
            modelBuilder.Entity<CreditCard>().Property(x => x.MontoAdeudado).IsConcurrencyToken();
            modelBuilder.Entity<CreditCard>().Property(x => x.Estado).IsConcurrencyToken();
            modelBuilder.Entity<LoanInstallment>().Property(x => x.MontoPagadoAcumulado).IsConcurrencyToken();
            // BasicEntity asigna el identificador antes de adjuntar un consumo a una tarjeta existente.
            modelBuilder.Entity<CreditCardConsumption>().Property(x => x.Id).ValueGeneratedNever();
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
