namespace ArtemisBanking.Core.Application.Dtos
{
    public record LoanAssignRequestDto(string ClientId, decimal Capital, double AnnualInterest, int TermMonths, string AdminId);
}
