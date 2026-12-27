using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Users.Commands.Update
{
    public record UpdateUserCommand(string Id, UserUpdateRequestDto Request) : IRequest;
}
