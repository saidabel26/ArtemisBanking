using System.Net;
using System.Net.Mail;
using ArtemisBanking.Core.Domain.Settings;
using Microsoft.Extensions.Options;

namespace ArtemisBanking.Infrastructure.Shared.Services
{
    internal class EmailService : IAppEmailSender
    {
        private readonly MailSettings _settings;
        public EmailService(IOptions<MailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendAsync(string toEmail, string subject, string htmlBody)
        {
            using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                Credentials = new NetworkCredential(_settings.SmtpUser, _settings.SmtpPass),
                EnableSsl = _settings.EnableSsl
            };

            if (Environment.GetEnvironmentVariable("ARTEMIS_MAIL_DIR") is { Length: > 0 } directory)
            {
                Directory.CreateDirectory(directory);
                client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                client.PickupDirectoryLocation = Path.GetFullPath(directory);
                client.EnableSsl = false;
            }
            using var message = new MailMessage
            {
                From = new MailAddress(_settings.EmailFrom, _settings.DisplayName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            message.To.Add(toEmail);
            await client.SendMailAsync(message);
        }
    }
}
