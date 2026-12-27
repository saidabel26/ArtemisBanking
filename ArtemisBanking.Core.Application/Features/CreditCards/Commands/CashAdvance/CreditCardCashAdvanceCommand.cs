using MediatR;

namespace ArtemisBanking.Core.Application.Features.CreditCards.Commands.CashAdvance
{
    public record CreditCardCashAdvanceCommand(string CardNumber, string CvcPlain, decimal Amount, string ToAccountNumber, Operator Actor) : IRequest;
}
