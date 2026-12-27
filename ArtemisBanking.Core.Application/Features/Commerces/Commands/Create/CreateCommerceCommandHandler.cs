using AutoMapper;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Commerces.Commands.Create
{
    public class CreateCommerceCommandHandler : IRequestHandler<CreateCommerceCommand, CommerceDto>
    {
        private readonly ICommerceRepository _repo;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        public CreateCommerceCommandHandler(IUnitOfWork uow, ICommerceRepository repo, IMapper mapper) { _uow = uow; _repo = repo; _mapper = mapper; }
        public async Task<CommerceDto> Handle(CreateCommerceCommand request, CancellationToken cancellationToken)
        {
            var entity = new Commerce { Name = request.Request.Name, Descripcion = request.Request.Descripcion, LogoUrl = request.Request.LogoUrl, Activo = true };
            await _repo.AddAsync(entity);
            await _uow.SaveChangesAsync();
            return _mapper.Map<CommerceDto>(entity);
        }
    }
}
