using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Admin.SavingsAccounts
{
    public class SavingsAccountCancelViewModel
    {
        [Required(ErrorMessage = "El número de cuenta es requerido")]
        [Display(Name = "Número de cuenta")]
        public string Number { get; set; } = string.Empty;
    }
}
