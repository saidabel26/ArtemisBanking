using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;
using ArtemisBanking.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Infrastructure.Persistence.Repositories
{
    internal class TellerOperationLogRepository : ITellerOperationLogRepository
    {
        private readonly AppDbContext _context;
        public TellerOperationLogRepository(AppDbContext context) { _context = context; }
        public async Task AddAsync(TellerOperationLog log) => await _context.TellerOperationLogs.AddAsync(log);
        public async Task<int> CountByTellerAndDateAsync(string tellerUserId, DateTime dateUtc, string? tipo = null)
        {
            var day = dateUtc.Date;
            var q = _context.TellerOperationLogs.Where(l => l.TellerUserId == tellerUserId && l.Fecha.Date == day);
            if (!string.IsNullOrWhiteSpace(tipo)) q = q.Where(l => l.TipoOperacion == tipo);
            return await q.CountAsync();
        }
    }
}
