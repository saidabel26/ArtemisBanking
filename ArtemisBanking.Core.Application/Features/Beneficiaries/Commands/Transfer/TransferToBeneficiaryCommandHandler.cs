using ArtemisBanking.Core.Application.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Beneficiaries.Commands.Transfer;

public class TransferToBeneficiaryCommandHandler(IAccountService accounts, OperationNotice notice, Domain.Interfaces.IBeneficiaryRepository beneficiaries)
    : IRequestHandler<TransferToBeneficiaryCommand>
{
    public async Task Handle(TransferToBeneficiaryCommand request, CancellationToken cancellationToken)
    {
        var beneficiary = await beneficiaries.GetByOwnerAndAccountAsync(request.OwnerUserId, request.BeneficiaryAccountNumber);
        if (beneficiary is null) throw new InvalidOperationException("Beneficiario no encontrado");
        var (from, to) = await accounts.TransferAsync(request.FromAccountNumber, request.BeneficiaryAccountNumber,
            request.Amount, new Operator(request.OwnerUserId), ownAccounts: false);
        await notice.TransferAsync(from, to, request.Amount);
    }
}
