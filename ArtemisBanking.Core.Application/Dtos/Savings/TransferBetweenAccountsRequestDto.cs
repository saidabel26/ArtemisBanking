namespace ArtemisBanking.Core.Application.Dtos
{
    public record TransferBetweenAccountsRequestDto(string FromNumber, string ToNumber, decimal Amount);
}
