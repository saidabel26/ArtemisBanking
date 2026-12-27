using MediatR;

namespace ArtemisBanking.Core.Application.Features.CreditCards.Commands.Cancel
{
    public record CancelCreditCardCommand(string Number) : IRequest;
}
