using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Domain.Interfaces
{
    public interface IBeneficiaryRepository
    {
        Task AddAsync(Beneficiary entity);
        Task RemoveAsync(Beneficiary entity);
        Task<List<Beneficiary>> GetByOwnerAsync(string ownerUserId);
        Task<Beneficiary?> GetByOwnerAndAccountAsync(string ownerUserId, string accountNumberDestino);
    }
}
