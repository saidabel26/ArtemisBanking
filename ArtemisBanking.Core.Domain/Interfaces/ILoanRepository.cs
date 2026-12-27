using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Common.Enums;

namespace ArtemisBanking.Core.Domain.Interfaces
{
    public interface ILoanRepository
    {
        Task<Loan?> GetActiveLoanByClientAsync(string clientId);
        Task AddAsync(Loan loan);
        Task UpdateAsync(Loan loan);
        Task<Loan?> GetByNumberAsync(string numero);
        Task<(List<Loan> Items, int Total)> GetPagedAsync(int page, int size, LoanStatus? status, string? clientId);
        Task<List<Loan>> GetByUserAsync(string userId);
        Task<List<Loan>> GetAllAsync();
    }
}
