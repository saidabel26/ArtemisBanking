using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;

namespace ArtemisBanking.Core.Application.Services
{
    internal class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactions;
        private readonly IUnitOfWork _uow;
        public TransactionService(ITransactionRepository transactions, IUnitOfWork uow) { _transactions = transactions; _uow = uow; }
        public async Task<Transaction> LogTransactionAsync(string origen, string beneficiario, decimal monto, TransactionType tipo)
        {
            var trans = new Transaction
            {
                Origen = origen,
                Beneficiario = beneficiario,
                Monto = monto,
                Tipo = tipo,
                Estado = TransactionState.Aprobada
            };
            await _transactions.AddAsync(trans);
            await _uow.SaveChangesAsync();
            return trans;
        }
    }
}
