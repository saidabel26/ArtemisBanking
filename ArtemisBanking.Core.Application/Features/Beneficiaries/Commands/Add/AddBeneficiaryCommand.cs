using MediatR;

namespace ArtemisBanking.Core.Application.Features.Beneficiaries.Commands.Add
{
    public record AddBeneficiaryCommand(string OwnerUserId, string AccountNumberDestino) : IRequest;
}
