using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Infrastructure.Persistence.Repositories
{
    internal class CommerceRepository : Core.Domain.Interfaces.ICommerceRepository
    {
        private readonly AppDbContext _context;
        public CommerceRepository(AppDbContext context) => _context = context;
        public Task<Commerce?> GetByIdAsync(Guid id) => _context.Commerces.FirstOrDefaultAsync(x => x.Id == id);
        public Task<Commerce?> GetByUserIdAsync(string userId) => _context.Commerces.FirstOrDefaultAsync(x => x.UsuarioComercioId == userId);
        public async Task<(List<Commerce> Items, int Total)> GetPagedAsync(int page, int size, bool onlyActive)
        {
            var query = _context.Commerces.AsQueryable();
            if (onlyActive) query = query.Where(c => c.Activo);
            var total = await query.CountAsync();
            var items = await query.OrderByDescending(c => c.CreatedAt).Skip((page - 1) * size).Take(size).ToListAsync();
            return (items, total);
        }
        public Task<List<Commerce>> GetAllActiveAsync() => _context.Commerces.Where(c => c.Activo).OrderByDescending(c => c.CreatedAt).ToListAsync();
        public async Task AddAsync(Commerce commerce) { await _context.Commerces.AddAsync(commerce); }
        public Task UpdateAsync(Commerce commerce) { _context.Commerces.Update(commerce); return Task.CompletedTask; }
    }
}
