using MediatR;

namespace ArtemisBanking.Core.Application.Features.CreditCards.Commands.PayFromSavings
{
    public record PayCreditCardFromSavingsCommand(string FromAccountNumber, string CardNumber, decimal Amount, Operator Actor) : IRequest;
}
