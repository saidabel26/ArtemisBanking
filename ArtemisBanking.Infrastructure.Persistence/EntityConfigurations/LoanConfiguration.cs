using ArtemisBanking.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtemisBanking.Infrastructure.Persistence.EntityConfigurations
{
    public class LoanConfiguration : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.HasIndex(x => x.Numero).IsUnique();
            builder.Property(x => x.Numero).HasMaxLength(9).IsRequired();
            builder.Property(x => x.MontoCapital).HasColumnType("decimal(18,2)");
            builder.HasMany(x => x.Cuotas).WithOne(c => c.Loan!).HasForeignKey(c => c.LoanId);
        }
    }
}
