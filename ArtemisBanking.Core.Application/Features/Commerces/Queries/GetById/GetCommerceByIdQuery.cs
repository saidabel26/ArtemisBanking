using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Commerces.Queries.GetById
{
    public record GetCommerceByIdQuery(string Id) : IRequest<CommerceDto?>;
}
