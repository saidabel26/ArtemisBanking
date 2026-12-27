using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Admin.Loans
{
    public class LoanAssignViewModel
    {
        public int Step { get; set; } = 1;

        [Required(ErrorMessage = "El cliente es requerido")]
        [Display(Name = "Cliente")]
        public string ClientId { get; set; } = string.Empty;

        [Required(ErrorMessage = "El capital es requerido")]
        [Range(1, double.MaxValue, ErrorMessage = "El capital debe ser mayor a 0")]
        [Display(Name = "Capital")]
        public decimal Capital { get; set; }

        [Required(ErrorMessage = "La tasa de interés es requerida")]
        [Range(0.01, 100, ErrorMessage = "La tasa debe estar entre 0.01% y 100%")]
        [Display(Name = "Tasa anual (%)")]
        public double AnnualInterest { get; set; }

        [Required(ErrorMessage = "El plazo es requerido")]
        [Display(Name = "Plazo (meses)")]
        public int TermMonths { get; set; }
    }
}
