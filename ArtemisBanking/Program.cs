using Microsoft.EntityFrameworkCore;
using ArtemisBanking.Core.Application; // extension
using ArtemisBanking.Infrastructure.Persistence;
using ArtemisBanking.Infrastructure.Identity;
using ArtemisBanking.Infrastructure.Shared;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Configuration of layered services
builder.Services.AddCoreApplication();
builder.Services.AddPersistenceInfrastructure(builder.Configuration);
builder.Services.AddIdentityInfrastructure(builder.Configuration);
builder.Services.AddSharedInfrastructure(builder.Configuration);

builder.Services.AddMemoryCache();
builder.Services.AddControllersWithViews();

// Configure the existing Identity cookie instead of adding a duplicate scheme
builder.Services.ConfigureApplicationCookie(opt =>
{
    opt.LoginPath = "/Account/Login";
    opt.AccessDeniedPath = "/Home/AccessDenied";
    opt.Events = new CookieAuthenticationEvents
    {
        OnRedirectToLogin = context =>
        {
            var uri = context.RedirectUri;
            var sep = uri.Contains('?') ? "&" : "?";
            context.Response.Redirect(uri + sep + "msg=noperms");
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Seed roles and default users for WebApp scenarios
if (app.Environment.IsDevelopment() && builder.Configuration.GetValue<bool>("Demo:Initialize"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var services = scope.ServiceProvider;
    await services.GetRequiredService<ArtemisBanking.Infrastructure.Persistence.Contexts.AppDbContext>().Database.MigrateAsync();
    await services.GetRequiredService<ArtemisBanking.Infrastructure.Identity.Contexts.IdentityContext>().Database.MigrateAsync();
    await app.Services.UseIdentitySeedAsync();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
