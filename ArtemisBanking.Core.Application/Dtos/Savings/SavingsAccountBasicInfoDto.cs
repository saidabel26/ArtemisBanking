namespace ArtemisBanking.Core.Application.Dtos.Savings
{
    public record SavingsAccountBasicInfoDto(
        string Number,
        string UserId,
        string OwnerFirstName,
        string OwnerLastName,
        string Status
    );
}
