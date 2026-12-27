using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.CreditCards.Commands.Issue
{
    public record IssueCreditCardCommand(string ClientId, decimal Limit, string AdminId, string CvcPlain) : IRequest<CreditCardResponseDto>;
}
