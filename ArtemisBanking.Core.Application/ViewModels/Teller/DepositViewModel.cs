using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Teller
{
    public class DepositViewModel
    {
        [Required(ErrorMessage = "El número de cuenta es requerido")]
        [Display(Name = "Número de cuenta destino")]
        public string Account { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        [Display(Name = "Monto a depositar")]
        public decimal Amount { get; set; }
    }
}
