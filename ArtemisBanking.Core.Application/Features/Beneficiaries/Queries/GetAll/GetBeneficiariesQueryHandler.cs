using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Beneficiaries.Queries.GetAll
{
    public class GetBeneficiariesQueryHandler : IRequestHandler<GetBeneficiariesQuery, IEnumerable<ArtemisBanking.Core.Domain.Entities.Beneficiary>>
    {
        private readonly IBeneficiaryRepository _repo;
        public GetBeneficiariesQueryHandler(IBeneficiaryRepository repo) { _repo = repo; }
        public async Task<IEnumerable<ArtemisBanking.Core.Domain.Entities.Beneficiary>> Handle(GetBeneficiariesQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetByOwnerAsync(request.OwnerUserId);
        }
    }
}
