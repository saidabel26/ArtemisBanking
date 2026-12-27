using ArtemisBanking.Core.Application.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.ExpressTransfer;

public class ExpressTransferCommandHandler(IAccountService accounts, OperationNotice notice)
    : IRequestHandler<ExpressTransferCommand>
{
    public async Task Handle(ExpressTransferCommand request, CancellationToken cancellationToken)
    {
        var (from, to) = await accounts.TransferAsync(request.FromNumber, request.ToNumber,
            request.Amount, request.Actor, ownAccounts: false);
        await notice.TransferAsync(from, to, request.Amount);
    }
}
