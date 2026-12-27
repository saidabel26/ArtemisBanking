using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Client.Transfers
{
    public class RemoveBeneficiaryViewModel
    {
        [Required(ErrorMessage = "El número de cuenta es requerido")]
        [Display(Name = "Número de cuenta")]
        public string AccountNumber { get; set; } = string.Empty;
    }
}
