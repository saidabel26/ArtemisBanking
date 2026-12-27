using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.Deposit
{
    public record DepositToAccountCommand(string AccountNumber, decimal Amount) : IRequest;
}
