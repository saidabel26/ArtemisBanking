using System.Threading.Tasks;

namespace ArtemisBanking.Infrastructure.Shared.Services
{
    public interface IAppEmailSender
    {
        Task SendAsync(string toEmail, string subject, string htmlBody);
    }
}
