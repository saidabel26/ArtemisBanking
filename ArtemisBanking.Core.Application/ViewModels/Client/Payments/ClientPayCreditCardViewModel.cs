using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Client.Payments
{
    public class ClientPayCreditCardViewModel
    {
        [Required(ErrorMessage = "La cuenta origen es requerida")]
        [Display(Name = "Cuenta origen")]
        public string From { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de tarjeta es requerido")]
        [Display(Name = "Número de tarjeta")]
        public string CardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        [Display(Name = "Monto a pagar")]
        public decimal Amount { get; set; }
    }
}
