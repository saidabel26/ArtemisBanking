using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Infrastructure.Persistence.Contexts;

namespace ArtemisBanking.Infrastructure.Persistence.Repositories
{
    internal class PaymentLogRepository : Core.Domain.Interfaces.IPaymentLogRepository
    {
        private readonly AppDbContext _context;
        public PaymentLogRepository(AppDbContext context) => _context = context;
        public async Task AddAsync(PaymentLog log)
        {
            await _context.PaymentLogs.AddAsync(log);
        }
    }
}
