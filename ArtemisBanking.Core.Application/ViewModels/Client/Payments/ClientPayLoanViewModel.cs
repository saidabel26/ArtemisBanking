using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Client.Payments
{
    public class ClientPayLoanViewModel
    {
        [Required(ErrorMessage = "La cuenta origen es requerida")]
        [Display(Name = "Cuenta origen")]
        public string From { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de préstamo es requerido")]
        [Display(Name = "Número de préstamo")]
        public string LoanNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        [Display(Name = "Monto a pagar")]
        public decimal Amount { get; set; }
    }
}
