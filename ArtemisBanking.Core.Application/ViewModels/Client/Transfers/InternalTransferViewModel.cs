using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Client.Transfers
{
    public class InternalTransferViewModel
    {
        [Required(ErrorMessage = "La cuenta origen es requerida")]
        [Display(Name = "Cuenta origen")]
        public string From { get; set; } = string.Empty;

        [Required(ErrorMessage = "La cuenta destino es requerida")]
        [Display(Name = "Cuenta destino")]
        public string To { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        [Display(Name = "Monto")]
        public decimal Amount { get; set; }
    }
}
