using MediatR;

namespace ArtemisBanking.Core.Application.Features.Loans.Commands.Pay
{
    public record PayLoanFromSavingsCommand(string FromAccountNumber, string LoanNumber, decimal Amount, Operator Actor) : IRequest;
}
