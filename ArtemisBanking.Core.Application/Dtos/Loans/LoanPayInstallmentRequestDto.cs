namespace ArtemisBanking.Core.Application.Dtos
{
    public record LoanPayInstallmentRequestDto(string LoanNumber, int InstallmentNumber, decimal Amount);
}
