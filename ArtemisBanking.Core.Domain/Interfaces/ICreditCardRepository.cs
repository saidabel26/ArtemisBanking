using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Common.Enums;

namespace ArtemisBanking.Core.Domain.Interfaces
{
    public interface ICreditCardRepository
    {
        Task<CreditCard?> GetByNumberAsync(string number);
        Task AddAsync(CreditCard card);
        Task UpdateAsync(CreditCard card);
        Task<(List<CreditCard> Items, int Total)> GetPagedAsync(int page, int size, CreditCardStatus? status, string? clientId);
        Task<List<CreditCard>> GetByUserAsync(string userId);
        Task<List<CreditCard>> GetAllAsync();
    }
}
