using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;

namespace ArtemisBanking.Core.Application.Services
{
    internal class CommerceService : ICommerceService
    {
        private readonly ICommerceRepository _commerces;
        private readonly IUnitOfWork _uow;
        public CommerceService(ICommerceRepository commerces, IUnitOfWork uow)
        { _commerces = commerces; _uow = uow; }

        public async Task<Commerce> RegisterCommerceAsync(string name, string descripcion, string logoUrl, string? usuarioComercioId)
        {
            var commerce = new Commerce
            {
                Name = name,
                Descripcion = descripcion,
                LogoUrl = logoUrl,
                Activo = true,
                UsuarioComercioId = usuarioComercioId
            };
            await _commerces.AddAsync(commerce);
            await _uow.SaveChangesAsync();
            return commerce;
        }
    }
}
