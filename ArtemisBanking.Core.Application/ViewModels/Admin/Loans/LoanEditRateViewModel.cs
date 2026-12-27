using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Admin.Loans
{
    public class LoanEditRateViewModel
    {
        [Required(ErrorMessage = "El número de préstamo es requerido")]
        [Display(Name = "Número de préstamo")]
        public string Number { get; set; } = string.Empty;

        [Required(ErrorMessage = "La nueva tasa es requerida")]
        [Range(0.01, 100, ErrorMessage = "La tasa debe estar entre 0.01% y 100%")]
        [Display(Name = "Nueva tasa anual (%)")]
        public double NewAnnualRate { get; set; }
    }
}
