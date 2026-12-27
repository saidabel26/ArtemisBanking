using AutoMapper;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Commerces.Queries.GetById
{
    public class GetCommerceByIdQueryHandler : IRequestHandler<GetCommerceByIdQuery, CommerceDto?>
    {
        private readonly ICommerceRepository _repo;
        private readonly IMapper _mapper;
        public GetCommerceByIdQueryHandler(ICommerceRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }
        public async Task<CommerceDto?> Handle(GetCommerceByIdQuery request, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(request.Id, out var id)) return null;
            var entity = await _repo.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<CommerceDto>(entity);
        }
    }
}
