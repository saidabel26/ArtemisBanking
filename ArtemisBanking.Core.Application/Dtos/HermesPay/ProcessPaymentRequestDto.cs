namespace ArtemisBanking.Core.Application.Dtos
{
    public record ProcessPaymentRequestDto(
        string CardNumber,
        string MonthExpirationCard,
        string YearExpirationCard,
        string CVC,
        decimal TransactionAmount
    );
}
