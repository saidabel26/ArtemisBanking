using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Common.Enums;

namespace ArtemisBanking.Core.Application.Interfaces
{
    public interface ITransactionService
    {
        Task<Transaction> LogTransactionAsync(string origen, string beneficiario, decimal monto, TransactionType tipo);
    }
}
