using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Admin.CreditCards
{
    public class CreditCardEditLimitViewModel
    {
        [Required(ErrorMessage = "El número de tarjeta es requerido")]
        [Display(Name = "Número de tarjeta")]
        public string Number { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nuevo límite es requerido")]
        [Range(1, double.MaxValue, ErrorMessage = "El límite debe ser mayor a 0")]
        [Display(Name = "Nuevo límite")]
        public decimal NewLimit { get; set; }
    }
}
