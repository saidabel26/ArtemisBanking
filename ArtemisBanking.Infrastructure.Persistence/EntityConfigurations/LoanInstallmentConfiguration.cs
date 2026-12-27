using ArtemisBanking.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtemisBanking.Infrastructure.Persistence.EntityConfigurations
{
    public class LoanInstallmentConfiguration : IEntityTypeConfiguration<LoanInstallment>
    {
        public void Configure(EntityTypeBuilder<LoanInstallment> builder)
        {
            builder.Property(x => x.ValorCuota).HasColumnType("decimal(18,2)");
            builder.Property(x => x.MontoPagadoAcumulado).HasColumnType("decimal(18,2)");
        }
    }
}
