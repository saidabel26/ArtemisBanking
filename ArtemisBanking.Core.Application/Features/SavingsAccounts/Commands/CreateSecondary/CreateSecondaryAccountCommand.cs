using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.CreateSecondary
{
    public record CreateSecondaryAccountCommand(string UserId, decimal InitialBalance = 0) : IRequest<SavingsAccountDto>;
}
