using System.Collections.Generic;
using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetByUser
{
    public record GetAccountsByUserQuery(string UserId) : IRequest<IEnumerable<SavingsAccountDto>>;
}
