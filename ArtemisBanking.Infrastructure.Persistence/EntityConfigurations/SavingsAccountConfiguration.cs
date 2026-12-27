using ArtemisBanking.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtemisBanking.Infrastructure.Persistence.EntityConfigurations
{
    public class SavingsAccountConfiguration : IEntityTypeConfiguration<SavingsAccount>
    {
        public void Configure(EntityTypeBuilder<SavingsAccount> builder)
        {
            builder.HasIndex(x => x.NumeroCuenta).IsUnique();
            builder.Property(x => x.NumeroCuenta).HasMaxLength(9).IsRequired();
            builder.Property(x => x.Balance).HasColumnType("decimal(18,2)");
        }
    }
}
