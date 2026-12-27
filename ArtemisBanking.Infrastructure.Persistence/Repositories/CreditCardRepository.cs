using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;
using ArtemisBanking.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Infrastructure.Persistence.Repositories
{
    internal class CreditCardRepository : ICreditCardRepository
    {
        private readonly AppDbContext _context;
        public CreditCardRepository(AppDbContext context) => _context = context;
        public Task<CreditCard?> GetByNumberAsync(string number) => _context.CreditCards.Include(c => c.Consumos).FirstOrDefaultAsync(x => x.Numero == number);
        public async Task AddAsync(CreditCard card) { await _context.CreditCards.AddAsync(card); }
        public Task UpdateAsync(CreditCard card) { _context.CreditCards.Update(card); return Task.CompletedTask; }

        public async Task<(List<CreditCard> Items, int Total)> GetPagedAsync(int page, int size, CreditCardStatus? status, string? clientId)
        {
            var query = _context.CreditCards.AsQueryable();
            if (status.HasValue) query = query.Where(c => c.Estado == status.Value);
            if (!string.IsNullOrWhiteSpace(clientId)) query = query.Where(c => c.ClienteId == clientId);
            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((page - 1) * size)
                .Take(size)
                .Include(c => c.Consumos)
                .ToListAsync();
            return (items, total);
        }
        public Task<List<CreditCard>> GetByUserAsync(string userId) =>
            _context.CreditCards.AsNoTracking().Where(x => x.ClienteId == userId && x.Estado == CreditCardStatus.Activa)
                .OrderByDescending(x => x.CreatedAt).ToListAsync();

        public Task<List<CreditCard>> GetAllAsync() => _context.CreditCards.ToListAsync();
    }
}
