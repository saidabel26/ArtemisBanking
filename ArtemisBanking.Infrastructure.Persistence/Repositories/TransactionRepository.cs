using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Infrastructure.Persistence.Repositories
{
    internal class TransactionRepository : Core.Domain.Interfaces.ITransactionRepository
    {
        private readonly AppDbContext _context;
        public TransactionRepository(AppDbContext context) { _context = context; }
        public async Task AddAsync(Transaction transaction) { await _context.Transactions.AddAsync(transaction); }
        public Task<List<Transaction>> GetByAccountIdAsync(Guid savingsAccountId)
            => _context.Transactions.Where(t => t.SavingsAccountId == savingsAccountId).OrderByDescending(t => t.Fecha).ToListAsync();

        public async Task<int> CountAsync(DateTime? dateUtc = null)
        {
            var q = _context.Transactions.AsQueryable();
            if (dateUtc.HasValue)
            {
                var day = dateUtc.Value.Date;
                q = q.Where(t => t.Fecha.Date == day);
            }
            return await q.CountAsync();
        }

        public async Task<int> CountPaymentsAsync(DateTime? dateUtc = null)
        {
            var q = _context.Transactions.AsQueryable();
            if (dateUtc.HasValue)
            {
                var day = dateUtc.Value.Date;
                q = q.Where(t => t.Fecha.Date == day);
            }
            q = q.Where(t => t.Estado == Core.Domain.Common.Enums.TransactionState.Aprobada &&
                (t.Origen.StartsWith("PAGO TARJETA ") || t.Origen.StartsWith("TARJETA ") ||
                 (t.Tipo == Core.Domain.Common.Enums.TransactionType.Debito &&
                  _context.Loans.Any(l => l.Numero == t.Beneficiario))));
            return await q.CountAsync();
        }
    }
}
