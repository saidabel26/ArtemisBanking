using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Domain.Interfaces
{
    public interface ITransactionRepository
    {
        Task AddAsync(Transaction transaction);
        Task<List<Transaction>> GetByAccountIdAsync(Guid savingsAccountId);
        Task<int> CountAsync(DateTime? dateUtc = null);
        Task<int> CountPaymentsAsync(DateTime? dateUtc = null);
    }
}
