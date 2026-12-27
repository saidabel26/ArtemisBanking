using ArtemisBanking.Core.Domain.Common;

namespace ArtemisBanking.Core.Domain.Entities
{
    public class Commerce : BasicEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
        public string? UsuarioComercioId { get; set; }
    }
}
