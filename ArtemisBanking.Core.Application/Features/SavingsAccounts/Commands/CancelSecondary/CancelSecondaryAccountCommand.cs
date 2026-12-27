using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.CancelSecondary
{
    public record CancelSecondaryAccountCommand(string Number) : IRequest;
}
