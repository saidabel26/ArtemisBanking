using System;
using Microsoft.AspNetCore.Identity;

namespace ArtemisBanking.Infrastructure.Identity.Entities
{
    public class AppUser : IdentityUser
    {
        public string Cedula { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
