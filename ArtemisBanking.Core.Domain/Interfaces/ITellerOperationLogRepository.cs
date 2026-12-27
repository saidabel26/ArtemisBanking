using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Domain.Interfaces
{
    public interface ITellerOperationLogRepository
    {
        Task AddAsync(TellerOperationLog log);
        Task<int> CountByTellerAndDateAsync(string tellerUserId, DateTime dateUtc, string? tipo = null);
    }
}
