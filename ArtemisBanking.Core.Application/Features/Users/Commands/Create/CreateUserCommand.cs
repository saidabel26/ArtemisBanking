using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Users.Commands.Create
{
    public record CreateUserCommand(UserCreateRequestDto Request) : IRequest<UserResponseDto>;
}
