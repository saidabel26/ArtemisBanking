using ArtemisBanking.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtemisBanking.Infrastructure.Persistence.EntityConfigurations
{
    public class CreditCardConfiguration : IEntityTypeConfiguration<CreditCard>
    {
        public void Configure(EntityTypeBuilder<CreditCard> builder)
        {
            builder.HasIndex(x => x.Numero).IsUnique();
            builder.Property(x => x.Numero).HasMaxLength(16).IsRequired();
            builder.Property(x => x.Limite).HasColumnType("decimal(18,2)");
            builder.Property(x => x.MontoAdeudado).HasColumnType("decimal(18,2)");
            builder.Property(x => x.FechaExpiracion).HasMaxLength(5);
            builder.HasMany(x => x.Consumos).WithOne(c => c.CreditCard!).HasForeignKey(c => c.CreditCardId);
        }
    }
}
