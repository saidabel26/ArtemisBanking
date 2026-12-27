using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetTransactions
{
    public class GetAccountTransactionsQueryHandler : IRequestHandler<GetAccountTransactionsQuery, IEnumerable<Transaction>>
    {
        private readonly ITransactionRepository _transactions;
        private readonly ISavingsAccountRepository _accounts;
        public GetAccountTransactionsQueryHandler(ITransactionRepository transactions, ISavingsAccountRepository accounts)
        { _transactions = transactions; _accounts = accounts; }
        public async Task<IEnumerable<Transaction>> Handle(GetAccountTransactionsQuery request, CancellationToken cancellationToken)
        {
            var acc = await _accounts.GetByNumberAsync(request.AccountNumber) ?? throw new KeyNotFoundException("Cuenta no encontrada");
            var list = await _transactions.GetByAccountIdAsync(acc.Id);
            return list;
        }
    }
}
