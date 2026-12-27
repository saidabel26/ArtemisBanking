using ArtemisBanking.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Infrastructure.Identity.Contexts
{
    public class IdentityContext : IdentityDbContext<AppUser>
    {
        public IdentityContext(DbContextOptions<IdentityContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Additional configuration for AppUser if needed
            builder.Entity<AppUser>(e =>
            {
                e.Property(p => p.Cedula).HasMaxLength(20);
                e.Property(p => p.Nombre).HasMaxLength(100);
                e.Property(p => p.Apellido).HasMaxLength(100);
            });
        }
    }
}
