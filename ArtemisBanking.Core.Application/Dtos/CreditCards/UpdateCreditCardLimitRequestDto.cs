namespace ArtemisBanking.Core.Application.Dtos
{
    public record UpdateCreditCardLimitRequestDto(string Number, decimal NewLimit);
}
