using MediatR;

namespace ArtemisBanking.Core.Application.Features.Beneficiaries.Commands.Remove
{
    public record RemoveBeneficiaryCommand(string OwnerUserId, string AccountNumberDestino) : IRequest;
}
