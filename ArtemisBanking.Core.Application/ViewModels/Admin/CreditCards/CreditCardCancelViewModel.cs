using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Admin.CreditCards
{
    public class CreditCardCancelViewModel
    {
        [Required(ErrorMessage = "El número de tarjeta es requerido")]
        [Display(Name = "Número de tarjeta")]
        public string Number { get; set; } = string.Empty;
    }
}
