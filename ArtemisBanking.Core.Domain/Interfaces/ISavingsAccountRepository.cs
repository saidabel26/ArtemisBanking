using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Domain.Interfaces
{
    public interface ISavingsAccountRepository
    {
        Task<SavingsAccount?> GetByNumberAsync(string number);
        Task<List<SavingsAccount>> GetByUserAsync(string userId);
        Task AddAsync(SavingsAccount account);
        Task UpdateAsync(SavingsAccount account);
        Task<(List<SavingsAccount> Items, int Total)> GetPagedAsync(int page, int size, AccountStatus? status, AccountType? type, string? userId);
        Task<List<SavingsAccount>> GetAllAsync();
    }
}
