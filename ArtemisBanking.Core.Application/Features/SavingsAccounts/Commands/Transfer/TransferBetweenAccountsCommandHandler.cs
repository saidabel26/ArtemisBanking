using ArtemisBanking.Core.Application.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.Transfer
{
    public class TransferBetweenAccountsCommandHandler : IRequestHandler<TransferBetweenAccountsCommand>
    {
        private readonly IAccountService _accounts;
        public TransferBetweenAccountsCommandHandler(IAccountService accounts) { _accounts = accounts; }
        public async Task Handle(TransferBetweenAccountsCommand request, CancellationToken cancellationToken)
        {
            await _accounts.TransferAsync(request.FromNumber, request.ToNumber, request.Amount, request.Actor, ownAccounts: true);
        }
    }
}
