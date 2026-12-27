using ArtemisBanking.Core.Application.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Loans.Commands.PayInstallment
{
    public class PayInstallmentCommandHandler(Domain.Interfaces.IUnitOfWork uow, ILoanService loanService) : IRequestHandler<PayInstallmentCommand>
    {
        public async Task Handle(PayInstallmentCommand request, CancellationToken cancellationToken)
        {
            await loanService.PayInstallmentAsync(request.LoanNumber, request.InstallmentNumber, request.Amount, request.Actor);
            await uow.SaveChangesAsync();
        }
    }
}
