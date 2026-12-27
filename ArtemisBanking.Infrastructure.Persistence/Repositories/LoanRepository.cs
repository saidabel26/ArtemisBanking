using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using ArtemisBanking.Core.Domain.Common.Enums;

namespace ArtemisBanking.Infrastructure.Persistence.Repositories
{
    internal class LoanRepository : Core.Domain.Interfaces.ILoanRepository
    {
        private readonly AppDbContext _context;
        public LoanRepository(AppDbContext context) => _context = context;
        public Task<Loan?> GetActiveLoanByClientAsync(string clientId) => _context.Loans.Include(l => l.Cuotas).FirstOrDefaultAsync(x => x.ClienteId == clientId && x.Estado == LoanStatus.Activo);
        public async Task AddAsync(Loan loan) { await _context.Loans.AddAsync(loan); }
        public Task UpdateAsync(Loan loan) { _context.Loans.Update(loan); return Task.CompletedTask; }
        public Task<Loan?> GetByNumberAsync(string numero) => _context.Loans.Include(l => l.Cuotas).FirstOrDefaultAsync(x => x.Numero == numero);

        public async Task<(List<Loan> Items, int Total)> GetPagedAsync(int page, int size, LoanStatus? status, string? clientId)
        {
            var query = _context.Loans.Include(l => l.Cuotas).AsQueryable();
            if (status.HasValue) query = query.Where(l => l.Estado == status);
            if (!string.IsNullOrWhiteSpace(clientId))
            {
                query = query.Where(l => l.ClienteId == clientId);
            }
            var total = await query.CountAsync();
            var items = await query.OrderByDescending(l => l.CreatedAt).Skip((page - 1) * size).Take(size).ToListAsync();
            return (items, total);
        }

        public Task<List<Loan>> GetByUserAsync(string userId) =>
            _context.Loans.AsNoTracking().Where(x => x.ClienteId == userId && x.Estado == LoanStatus.Activo)
                .OrderByDescending(x => x.CreatedAt).ToListAsync();

        public Task<List<Loan>> GetAllAsync() => _context.Loans.Include(l => l.Cuotas).ToListAsync();
    }
}
