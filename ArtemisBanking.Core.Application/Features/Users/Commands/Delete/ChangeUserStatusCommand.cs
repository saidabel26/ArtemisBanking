using MediatR;

namespace ArtemisBanking.Core.Application.Features.Users.Commands.Delete
{
    public record ChangeUserStatusCommand(string Id, bool Active) : IRequest;
}
