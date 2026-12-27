using AutoMapper;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Commerces.Queries.GetPaged
{
    public class GetCommercesPagedQueryHandler : IRequestHandler<GetCommercesPagedQuery, (IEnumerable<CommerceDto> Items, int Page, int Size, int Total)>
    {
        private readonly ICommerceRepository _repo;
        private readonly IMapper _mapper;
        public GetCommercesPagedQueryHandler(ICommerceRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }
        public async Task<(IEnumerable<CommerceDto> Items, int Page, int Size, int Total)> Handle(GetCommercesPagedQuery request, CancellationToken cancellationToken)
        {
            var (items, total) = await _repo.GetPagedAsync(request.Page, request.Size, request.OnlyActive);
            var mapped = items.Select(_mapper.Map<CommerceDto>);
            return (mapped, request.Page, request.Size, total);
        }
    }
}
