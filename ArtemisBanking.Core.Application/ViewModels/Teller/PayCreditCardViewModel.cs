using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Teller
{
    public class PayCreditCardViewModel
    {
        [Required(ErrorMessage = "La cuenta origen es requerida")]
        [Display(Name = "Cuenta origen")]
        public string FromAccount { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de tarjeta es requerido")]
        [StringLength(16, MinimumLength = 16, ErrorMessage = "El número de tarjeta debe tener 16 dígitos")]
        [Display(Name = "Número de tarjeta")]
        public string CardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        [Display(Name = "Monto a pagar")]
        public decimal Amount { get; set; }
    }
}
