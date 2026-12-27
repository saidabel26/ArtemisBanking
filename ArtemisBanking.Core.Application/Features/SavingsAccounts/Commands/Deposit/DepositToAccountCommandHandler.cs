using ArtemisBanking.Core.Application.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.Deposit
{
    public class DepositToAccountCommandHandler : IRequestHandler<DepositToAccountCommand>
    {
        private readonly IAccountService _accounts;
        private readonly OperationNotice _notice;
        private readonly Core.Domain.Interfaces.ISavingsAccountRepository _repo;
        public DepositToAccountCommandHandler(IAccountService accounts, OperationNotice notice, Core.Domain.Interfaces.ISavingsAccountRepository repo) { _accounts = accounts; _notice = notice;  _repo = repo; }
        public async Task Handle(DepositToAccountCommand request, CancellationToken cancellationToken)
        {
            await _accounts.DepositAsync(request.AccountNumber, request.Amount);
            // Email
            var acc = await _repo.GetByNumberAsync(request.AccountNumber);
            if (acc != null)
            {
                
                var last4Acc = acc.NumeroCuenta[^4..];
                await _notice.SendAsync(acc.UserId, $"Depósito realizado a su cuenta [{last4Acc}]",
                    $"Se depositó RD${request.Amount:F2} a su cuenta {last4Acc} el {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}.");
            }
        }
    }
}
