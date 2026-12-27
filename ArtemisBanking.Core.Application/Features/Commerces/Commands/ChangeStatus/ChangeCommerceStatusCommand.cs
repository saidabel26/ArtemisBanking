using MediatR;

namespace ArtemisBanking.Core.Application.Features.Commerces.Commands.ChangeStatus
{
    public record ChangeCommerceStatusCommand(string Id, bool Status) : IRequest;
}
