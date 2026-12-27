namespace ArtemisBanking.Core.Application.ViewModels.Client
{
    public class ClientHomeViewModel : ArtemisBanking.Core.Application.ViewModels.BasicViewModel
    {
        public IEnumerable<SavingsAccountItem> Accounts { get; set; } = Array.Empty<SavingsAccountItem>();
        public IEnumerable<CreditCardItem> Cards { get; set; } = Array.Empty<CreditCardItem>();
        public IEnumerable<LoanItem> Loans { get; set; } = Array.Empty<LoanItem>();
    }

    public record SavingsAccountItem(string Number, decimal Balance, string Status, bool Principal);
    public record CreditCardItem(string Number, decimal Limit, decimal Debt, string Status, string Expiration);
    public record LoanItem(string Number, decimal Capital, double AnnualInterest, int TermMonths, string Status);
}
