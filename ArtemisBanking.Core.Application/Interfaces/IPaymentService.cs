using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentLog> ProcessCommercePaymentAsync(string cardNumber, decimal monto, string commerceName, int commerceId);
    }
}
