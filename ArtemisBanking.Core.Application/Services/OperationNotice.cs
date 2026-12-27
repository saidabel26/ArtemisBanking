using ArtemisBanking.Core.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ArtemisBanking.Core.Application;

public sealed class OperationNotice(IIdentityService identity, IEmailService email, ILogger<OperationNotice> logger)
{
    // El asiento ya fue confirmado. Un aviso fallido no altera el resultado ni impide el siguiente.
    public async Task SendAsync(string userId, string subject, string body)
    {
        try
        {
            var user = await identity.GetByIdAsync(userId);
            if (user is null) throw new InvalidOperationException();
            await email.SendAsync(user.Email, subject, body);
        }
        catch (Exception ex)
        {
            logger.LogWarning("Aviso de operación no entregado ({ErrorType}).", ex.GetType().Name);
        }
    }

    private static string LastFour(string number) => number.Length < 4 ? "----" : number[^4..];

    public async Task TransferAsync(Domain.Entities.SavingsAccount from, Domain.Entities.SavingsAccount to, decimal amount)
    {
        var when = DateTime.UtcNow;
        await SendAsync(from.UserId, $"Transacción realizada a la cuenta [{LastFour(to.NumeroCuenta)}]",
            $"Envío de RD$ {amount:F2} el {when:yyyy-MM-dd HH:mm:ss} UTC.");
        await SendAsync(to.UserId, $"Transacción recibida desde la cuenta [{LastFour(from.NumeroCuenta)}]",
            $"Recepción de RD$ {amount:F2} el {when:yyyy-MM-dd HH:mm:ss} UTC.");
    }
}
