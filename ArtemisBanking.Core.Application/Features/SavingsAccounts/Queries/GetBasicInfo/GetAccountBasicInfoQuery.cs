using ArtemisBanking.Core.Application.Dtos.Savings;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetBasicInfo
{
    public record GetAccountBasicInfoQuery(string AccountNumber) : IRequest<SavingsAccountBasicInfoDto?>;
}
