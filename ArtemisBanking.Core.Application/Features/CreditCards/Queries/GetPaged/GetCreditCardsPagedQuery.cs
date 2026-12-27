using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.CreditCards.Queries.GetPaged
{
    public record GetCreditCardsPagedQuery(int Page, int Size, string? Cedula, string? Estado)
        : IRequest<PagedResultDto<CreditCardListItemDto>>;
}
