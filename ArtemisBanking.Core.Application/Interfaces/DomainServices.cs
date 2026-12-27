using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Application.Interfaces
{
    public interface ILoanAmortizationService
    {
        List<LoanInstallment> GenerateSchedule(decimal capital, double interesAnual, int plazoMeses, DateTime fechaCreacion);
    }

    public interface IUniqueNumberGenerator
    {
        Task<string> GenerateUniqueAccountOrLoanNumberAsync(); // 9 dígitos
        Task<string> GenerateUniqueCreditCardNumberAsync(); // 16 dígitos
        string GenerateCvcHash(string plain3Digits);
    }

    public interface IRiskAssessmentService
    {
        Task<decimal> GetAverageClientDebtAsync();
        Task<decimal> GetClientTotalDebtAsync(string clientId);
        Task<bool> IsHighRiskAsync(string clientId, decimal nuevoPrestamoTotalConInteres);
    }
}
