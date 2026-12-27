using ArtemisBanking.Core.Application.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.Withdraw
{
    public class WithdrawFromAccountCommandHandler : IRequestHandler<WithdrawFromAccountCommand>
    {
        private readonly IAccountService _accounts;
        private readonly OperationNotice _notice;
        private readonly Core.Domain.Interfaces.ISavingsAccountRepository _repo;
        public WithdrawFromAccountCommandHandler(IAccountService accounts, OperationNotice notice, Core.Domain.Interfaces.ISavingsAccountRepository repo) { _accounts = accounts; _notice = notice;  _repo = repo; }
        public async Task Handle(WithdrawFromAccountCommand request, CancellationToken cancellationToken)
        {
            await _accounts.WithdrawAsync(request.AccountNumber, request.Amount);
            // Email
            var acc = await _repo.GetByNumberAsync(request.AccountNumber);
            if (acc != null)
            {
                
                var last4Acc = acc.NumeroCuenta[^4..];
                await _notice.SendAsync(acc.UserId, $"Retiro realizado a su cuenta [{last4Acc}]",
                    $"Se retiró RD${request.Amount:F2} de su cuenta {last4Acc} el {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}.");
            }
        }
    }
}
