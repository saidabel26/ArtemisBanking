using ArtemisBanking.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtemisBanking.Infrastructure.Persistence.EntityConfigurations
{
    public class CreditCardConsumptionConfiguration : IEntityTypeConfiguration<CreditCardConsumption>
    {
        public void Configure(EntityTypeBuilder<CreditCardConsumption> builder)
        {
            builder.Property(x => x.Monto).HasColumnType("decimal(18,2)");
        }
    }
}
