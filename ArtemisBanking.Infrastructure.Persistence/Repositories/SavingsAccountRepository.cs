using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Infrastructure.Persistence.Repositories
{
    internal class SavingsAccountRepository : Core.Domain.Interfaces.ISavingsAccountRepository
    {
        private readonly AppDbContext _context;
        public SavingsAccountRepository(AppDbContext context) => _context = context;
        public Task<SavingsAccount?> GetByNumberAsync(string number) => _context.SavingsAccounts.FirstOrDefaultAsync(x => x.NumeroCuenta == number);
        public Task<List<SavingsAccount>> GetByUserAsync(string userId) => _context.SavingsAccounts.Where(x => x.UserId == userId && x.Estado == Core.Domain.Common.Enums.AccountStatus.Activa).ToListAsync();
        public async Task AddAsync(SavingsAccount account) { await _context.SavingsAccounts.AddAsync(account); }
        public Task UpdateAsync(SavingsAccount account) { _context.SavingsAccounts.Update(account); return Task.CompletedTask; }

        public async Task<(List<SavingsAccount> Items, int Total)> GetPagedAsync(int page, int size, AccountStatus? status, AccountType? type, string? userId)
        {
            var query = _context.SavingsAccounts.AsQueryable();
            if (status.HasValue) query = query.Where(a => a.Estado == status.Value);
            if (type.HasValue) query = query.Where(a => a.TipoCuenta == type.Value);
            if (!string.IsNullOrWhiteSpace(userId)) query = query.Where(a => a.UserId == userId);
            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.CreatedAt)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();
            return (items, total);
        }

        public Task<List<SavingsAccount>> GetAllAsync() => _context.SavingsAccounts.ToListAsync();
    }
}
