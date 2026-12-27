using System.ComponentModel.DataAnnotations;

namespace ArtemisBanking.Core.Application.ViewModels.Admin.Users
{
    public class UserEditViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Correo")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Nombre")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Apellido")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Cédula")]
        public string Cedula { get; set; } = string.Empty;

        [Display(Name = "Activo")]
        public bool Active { get; set; }

        [Display(Name = "Monto adicional (si es cliente)")]
        [Range(0, double.MaxValue)]
        public decimal? AdditionalAmount { get; set; }
    }
}
