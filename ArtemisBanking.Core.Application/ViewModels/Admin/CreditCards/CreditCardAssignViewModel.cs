using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Admin.CreditCards
{
    public class CreditCardAssignViewModel
    {
        public int Step { get; set; } = 1;

        [Required(ErrorMessage = "El cliente es requerido")]
        [Display(Name = "Cliente")]
        public string ClientId { get; set; } = string.Empty;

        [Required(ErrorMessage = "El límite es requerido")]
        [Range(1, double.MaxValue, ErrorMessage = "El límite debe ser mayor a 0")]
        [Display(Name = "Límite de crédito")]
        public decimal Limit { get; set; }
    }
}
