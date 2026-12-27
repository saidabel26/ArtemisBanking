using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Commerces.Commands.ChangeStatus
{
    public class ChangeCommerceStatusCommandHandler : IRequestHandler<ChangeCommerceStatusCommand>
    {
        private readonly ICommerceRepository _repo;
        private readonly IIdentityService _identity;
        private readonly IUnitOfWork _uow;
        public ChangeCommerceStatusCommandHandler(IUnitOfWork uow, ICommerceRepository repo, IIdentityService identity)
        { _uow = uow; _repo = repo; _identity = identity; }
        public async Task Handle(ChangeCommerceStatusCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repo.GetByIdAsync(Guid.Parse(request.Id)) ?? throw new KeyNotFoundException("Comercio no encontrado");
            entity.Activo = request.Status;
            await _repo.UpdateAsync(entity);
            await _uow.SaveChangesAsync();

            await _identity.HandleCommerceStatusChangeAsync(entity.UsuarioComercioId, request.Status);
        }
    }
}
