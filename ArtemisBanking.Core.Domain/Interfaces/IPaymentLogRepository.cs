using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Domain.Interfaces
{
    public interface IPaymentLogRepository
    {
        Task AddAsync(PaymentLog log);
    }
}
