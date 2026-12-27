using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetBasicInfo;

public record GetAccountBalance(string Number) : IRequest<decimal>;
internal class GetAccountBalanceHandler(ISavingsAccountRepository accounts) : IRequestHandler<GetAccountBalance, decimal>
{
    public async Task<decimal> Handle(GetAccountBalance query, CancellationToken token) =>
        (await accounts.GetByNumberAsync(query.Number))?.Balance ?? 0;
}
