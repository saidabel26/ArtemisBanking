using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Beneficiaries.Commands.Remove
{
    public class RemoveBeneficiaryCommandHandler : IRequestHandler<RemoveBeneficiaryCommand>
    {
        private readonly IBeneficiaryRepository _repo;
        private readonly IUnitOfWork _uow;
        public RemoveBeneficiaryCommandHandler(IUnitOfWork uow, IBeneficiaryRepository repo) { _uow = uow; _repo = repo; }
        public async Task Handle(RemoveBeneficiaryCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repo.GetByOwnerAndAccountAsync(request.OwnerUserId, request.AccountNumberDestino) ?? throw new KeyNotFoundException("Beneficiario no encontrado");
            await _repo.RemoveAsync(entity);
            await _uow.SaveChangesAsync();
        }
    }
}
