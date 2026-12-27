using System.Collections.Generic;

namespace ArtemisBanking.Core.Application.Dtos
{
    public record CreditCardResponseDto(
        string Id,
        string Number,
        decimal Limit,
        decimal Debt,
        string Expiration,
        string Status,
        string ClientId,
        string AdminId,
        IEnumerable<CreditCardConsumptionDto> Consumptions);
}
