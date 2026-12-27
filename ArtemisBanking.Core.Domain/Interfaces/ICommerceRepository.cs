using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Domain.Interfaces
{
    public interface ICommerceRepository
    {
        Task<Commerce?> GetByIdAsync(Guid id);
        Task<Commerce?> GetByUserIdAsync(string userId);
        Task<(List<Commerce> Items, int Total)> GetPagedAsync(int page, int size, bool onlyActive);
        Task<List<Commerce>> GetAllActiveAsync();
        Task AddAsync(Commerce commerce);
        Task UpdateAsync(Commerce commerce);
    }
}
