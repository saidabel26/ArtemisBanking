using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Commerces.Queries.GetPaged
{
    public record GetCommercesPagedQuery(int Page, int Size, bool OnlyActive) : IRequest<(IEnumerable<CommerceDto> Items, int Page, int Size, int Total)>;
}
