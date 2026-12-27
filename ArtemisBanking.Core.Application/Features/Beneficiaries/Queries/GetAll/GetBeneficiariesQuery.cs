using ArtemisBanking.Core.Domain.Entities;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Beneficiaries.Queries.GetAll
{
    public record GetBeneficiariesQuery(string OwnerUserId) : IRequest<IEnumerable<ArtemisBanking.Core.Domain.Entities.Beneficiary>>;
}
