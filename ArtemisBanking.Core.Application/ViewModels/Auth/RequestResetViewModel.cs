using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Auth
{
    public class RequestResetViewModel
    {
        [Required]
        [Display(Name = "Usuario")]
        public string UserName { get; set; } = string.Empty;
    }
}
