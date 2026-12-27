namespace ArtemisBanking.Core.Application.Dtos
{
    public record IssueCreditCardRequestDto(string ClientId, decimal Limit, string AdminId, string CvcPlain);
}
