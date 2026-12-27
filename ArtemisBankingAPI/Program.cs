using Microsoft.EntityFrameworkCore;
using ArtemisBankingAPI.Extensions;
using ArtemisBanking.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Custom services (Core, Persistence, Identity, Shared, Swagger/JWT configured in AddApiServices)
builder.Services.AddApiServices(builder.Configuration);

var app = builder.Build();

// Seed Identity roles/users
if (app.Environment.IsDevelopment() && builder.Configuration.GetValue<bool>("Demo:Initialize"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var services = scope.ServiceProvider;
    await services.GetRequiredService<ArtemisBanking.Infrastructure.Persistence.Contexts.AppDbContext>().Database.MigrateAsync();
    await services.GetRequiredService<ArtemisBanking.Infrastructure.Identity.Contexts.IdentityContext>().Database.MigrateAsync();
    await app.Services.UseIdentitySeedAsync();
}

// Pipeline (Swagger only in Development configured in UseApiConfiguration)
app.UseApiConfiguration();

app.Run();
