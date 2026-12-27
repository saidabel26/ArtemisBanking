using MediatR;

namespace ArtemisBanking.Core.Application.Features.CreditCards.Commands.UpdateLimit
{
    public record UpdateCreditCardLimitCommand(string Number, decimal NewLimit) : IRequest;
}
