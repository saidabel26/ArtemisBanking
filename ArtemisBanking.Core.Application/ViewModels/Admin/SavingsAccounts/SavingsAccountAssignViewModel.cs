using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Admin.SavingsAccounts
{
    public class SavingsAccountAssignViewModel
    {
        public int Step { get; set; } = 1;

        [Required(ErrorMessage = "El usuario es requerido")]
        [Display(Name = "Usuario")]
        public string UserId { get; set; } = string.Empty;
    }
}
