using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.Withdraw
{
    public record WithdrawFromAccountCommand(string AccountNumber, decimal Amount) : IRequest;
}
