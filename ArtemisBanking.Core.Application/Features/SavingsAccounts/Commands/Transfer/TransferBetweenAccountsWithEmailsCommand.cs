using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.Transfer
{
    public record TransferBetweenAccountsWithEmailsCommand(string FromNumber, string ToNumber, decimal Amount, Operator Actor) : IRequest;
}
