using ArtemisBanking.Core.Domain.Settings;
using ArtemisBanking.Infrastructure.Shared.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ArtemisBanking.Infrastructure.Shared
{
    public static class ServicesRegistration
    {
        public static IServiceCollection AddSharedInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MailSettings>(configuration.GetSection("MailSettings"));
            services.AddScoped<IAppEmailSender, EmailService>();
            services.AddScoped<ArtemisBanking.Core.Application.Interfaces.IEmailService, EmailServiceAdapter>();
            return services;
        }
    }

    internal class EmailServiceAdapter : ArtemisBanking.Core.Application.Interfaces.IEmailService
    {
        private readonly IAppEmailSender _impl;
        public EmailServiceAdapter(IAppEmailSender impl) { _impl = impl; }
        public Task SendAsync(string toEmail, string subject, string htmlBody) => _impl.SendAsync(toEmail, subject, htmlBody);
    }
}
