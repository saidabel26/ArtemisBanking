using ArtemisBanking.Infrastructure.Identity.Contexts;
using ArtemisBanking.Infrastructure.Identity.Entities;
using ArtemisBanking.Infrastructure.Identity.Seeds;
using ArtemisBanking.Infrastructure.Identity.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ArtemisBanking.Infrastructure.Identity
{
    public static class ServicesRegistration
    {
        public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("IdentityConnection")
                ?? configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Falta DefaultConnection");

            services.AddDataProtection().SetApplicationName("ArtemisBanking");
            services.AddDbContext<IdentityContext>(options => options.UseSqlServer(connectionString));

            services
                .AddIdentity<AppUser, IdentityRole>(options =>
                {
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequiredLength = 8;

                    options.User.RequireUniqueEmail = true;

                    options.SignIn.RequireConfirmedAccount = false; // usaremos flag Activo en AppUser
                })
                .AddEntityFrameworkStores<IdentityContext>()
                .AddDefaultTokenProviders();

            // Application services for WebApp/API
            services.AddScoped<BaseAccountService>();
            services.AddScoped<AccountServiceForWebAPI>();
            services.AddScoped<AccountServiceForWebAPP>();
            services.AddScoped<Core.Application.Interfaces.IAccountServiceForWebApp, AccountServiceForWebAPP>();
            services.AddScoped<Core.Application.Interfaces.IIdentityService, IdentityService>();

            // Seeder helpers
            services.AddTransient<DefaultRoles>();
            services.AddTransient<DefaultAdminUser>();

            return services;
        }

        public static async Task UseIdentitySeedAsync(this IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var roleSeeder = scope.ServiceProvider.GetRequiredService<DefaultRoles>();
            var userSeeder = scope.ServiceProvider.GetRequiredService<DefaultAdminUser>();
            await roleSeeder.SeedAsync();
            await userSeeder.SeedAsync();
        }
    }
}
