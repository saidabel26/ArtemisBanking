using ArtemisBanking.Core.Application.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.Transfer;

public class TransferBetweenAccountsWithEmailsCommandHandler(IAccountService accounts, OperationNotice notice)
    : IRequestHandler<TransferBetweenAccountsWithEmailsCommand>
{
    public async Task Handle(TransferBetweenAccountsWithEmailsCommand request, CancellationToken cancellationToken)
    {
        var (from, to) = await accounts.TransferAsync(request.FromNumber, request.ToNumber,
            request.Amount, request.Actor, ownAccounts: false);
        await notice.TransferAsync(from, to, request.Amount);
    }
}
