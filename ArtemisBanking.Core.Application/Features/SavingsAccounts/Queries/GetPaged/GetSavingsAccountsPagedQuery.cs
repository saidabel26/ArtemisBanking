using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetPaged
{
    public record GetSavingsAccountsPagedQuery(int Page, int Size, string? Cedula, string? Estado, string? Tipo)
        : IRequest<PagedResultDto<SavingsAccountDto>>;
}
