using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Commerces.Commands.Create
{
    public record CreateCommerceCommand(CommerceCreateRequestDto Request) : IRequest<CommerceDto>;
}
