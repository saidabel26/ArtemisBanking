using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.CreditCards.Queries.GetByNumber
{
    public record GetCreditCardByNumberQuery(string Number) : IRequest<CreditCardResponseDto?>;
}
