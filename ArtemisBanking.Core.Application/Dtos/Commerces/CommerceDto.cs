namespace ArtemisBanking.Core.Application.Dtos
{
    public record CommerceDto(string Id, string Name, string Descripcion, string LogoUrl, bool Activo, string? UsuarioComercioId);
}
