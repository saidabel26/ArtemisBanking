using System.ComponentModel.DataAnnotations;
using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Application.ViewModels.Admin.SavingsAccounts
{
    public class SavingsAccountDetailsViewModel
    {
        [Display(Name = "Número de cuenta")]
        public string Number { get; set; } = string.Empty;

        [Display(Name = "Transacciones")]
        public IEnumerable<Transaction> Transactions { get; set; } = Enumerable.Empty<Transaction>();
    }
}
