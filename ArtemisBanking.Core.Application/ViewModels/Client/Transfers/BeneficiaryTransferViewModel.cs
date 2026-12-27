using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Client.Transfers
{
    public class BeneficiaryTransferViewModel
    {
        [Required(ErrorMessage = "La cuenta origen es requerida")]
        [Display(Name = "Cuenta origen")]
        public string From { get; set; } = string.Empty;

        [Required(ErrorMessage = "El beneficiario es requerido")]
        [Display(Name = "Beneficiario")]
        public string Beneficiary { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        [Display(Name = "Monto")]
        public decimal Amount { get; set; }
    }
}
