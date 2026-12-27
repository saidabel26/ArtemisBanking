using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Client.Payments
{
    public class CashAdvanceViewModel
    {
        [Required(ErrorMessage = "El número de tarjeta es requerido")]
        [StringLength(16, MinimumLength = 16, ErrorMessage = "El número de tarjeta debe tener 16 dígitos")]
        [Display(Name = "Número de tarjeta")]
        public string CardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "El CVC es requerido")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "El CVC debe tener 3 dígitos")]
        [Display(Name = "CVC")]
        public string Cvc { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        [Display(Name = "Monto del avance")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "La cuenta destino es requerida")]
        [Display(Name = "Cuenta destino")]
        public string ToAccount { get; set; } = string.Empty;
    }
}
