using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Users.Queries.GetById
{
    public record GetUserByIdQuery(string Id) : IRequest<UserResponseDto?>;
}
