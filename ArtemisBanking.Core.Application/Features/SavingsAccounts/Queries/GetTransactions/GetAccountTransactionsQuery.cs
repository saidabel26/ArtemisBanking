using System.Collections.Generic;
using ArtemisBanking.Core.Domain.Entities;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetTransactions
{
    public record GetAccountTransactionsQuery(string AccountNumber) : IRequest<IEnumerable<Transaction>>;
}
