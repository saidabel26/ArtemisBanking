using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.HermesPay.Queries.GetTransactions
{
    public record GetCommerceTransactionsQuery(string CommerceId, int Page, int Size, string? UserRoleFromToken, string? UserIdFromToken) : IRequest<PagedResultDto<CommerceTransactionDto>>;
}
