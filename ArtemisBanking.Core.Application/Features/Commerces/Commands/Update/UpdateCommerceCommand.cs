using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Commerces.Commands.Update
{
    public record UpdateCommerceCommand(string Id, CommerceUpdateRequestDto Request) : IRequest;
}
