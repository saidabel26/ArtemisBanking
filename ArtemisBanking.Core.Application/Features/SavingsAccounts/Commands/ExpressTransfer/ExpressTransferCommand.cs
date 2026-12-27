using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.ExpressTransfer
{
    public record ExpressTransferCommand(string FromNumber, string ToNumber, decimal Amount, Operator Actor) : IRequest;
}
