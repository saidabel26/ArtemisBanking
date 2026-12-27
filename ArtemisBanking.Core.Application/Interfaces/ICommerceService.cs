using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Application.Interfaces
{
    public interface ICommerceService
    {
        Task<Commerce> RegisterCommerceAsync(string name, string descripcion, string logoUrl, string? usuarioComercioId);
    }
}
