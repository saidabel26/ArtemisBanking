using MediatR;

namespace ArtemisBanking.Core.Application.Features.Beneficiaries.Commands.Transfer
{
    public record TransferToBeneficiaryCommand(string OwnerUserId, string FromAccountNumber, string BeneficiaryAccountNumber, decimal Amount) : IRequest;
}
