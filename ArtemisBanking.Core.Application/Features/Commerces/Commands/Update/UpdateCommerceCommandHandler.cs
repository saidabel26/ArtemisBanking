using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Commerces.Commands.Update
{
    public class UpdateCommerceCommandHandler : IRequestHandler<UpdateCommerceCommand>
    {
        private readonly ICommerceRepository _repo;
        private readonly IUnitOfWork _uow;
        public UpdateCommerceCommandHandler(IUnitOfWork uow, ICommerceRepository repo) { _uow = uow; _repo = repo; }
        public async Task Handle(UpdateCommerceCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repo.GetByIdAsync(Guid.Parse(request.Id)) ?? throw new KeyNotFoundException("Comercio no encontrado");
            entity.Name = request.Request.Name; entity.Descripcion = request.Request.Descripcion; entity.LogoUrl = request.Request.LogoUrl;
            await _repo.UpdateAsync(entity);
            await _uow.SaveChangesAsync();
        }
    }
}
