using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Application.Interfaces
{
    public interface ILoanService
    {
        Task<Loan> RequestLoanAsync(string clientId, decimal capital, double interesAnual, int plazoMeses, string adminId, bool bypassRisk = false);
        Task<decimal> PayInstallmentAsync(string loanNumber, int cuotaNumero, decimal amount, Operator actor);
    }
}
