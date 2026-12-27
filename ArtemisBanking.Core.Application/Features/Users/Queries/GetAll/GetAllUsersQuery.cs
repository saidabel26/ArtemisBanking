using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Users.Queries.GetAll
{
    public record GetAllUsersQuery(int Page, int Size, string? Role, string? Cedula = null) : IRequest<PagedResultDto<UserResponseDto>>;
}
