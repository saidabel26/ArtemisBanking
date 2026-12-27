using MediatR;

namespace ArtemisBanking.Core.Application.Features.Loans.Commands.PayInstallment
{
    public record PayInstallmentCommand(string LoanNumber, int InstallmentNumber, decimal Amount, Operator Actor) : IRequest;
}
