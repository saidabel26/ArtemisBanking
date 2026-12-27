using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;
using ArtemisBanking.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Infrastructure.Persistence.Repositories
{
    internal class BeneficiaryRepository : IBeneficiaryRepository
    {
        private readonly AppDbContext _context;
        public BeneficiaryRepository(AppDbContext context) { _context = context; }
        public Task AddAsync(Beneficiary entity) { _context.Beneficiaries.Add(entity); return Task.CompletedTask; }
        public Task RemoveAsync(Beneficiary entity) { _context.Beneficiaries.Remove(entity); return Task.CompletedTask; }
        public Task<List<Beneficiary>> GetByOwnerAsync(string ownerUserId) => _context.Beneficiaries.Where(b => b.OwnerUserId == ownerUserId).ToListAsync();
        public Task<Beneficiary?> GetByOwnerAndAccountAsync(string ownerUserId, string accountNumberDestino)
            => _context.Beneficiaries.FirstOrDefaultAsync(b => b.OwnerUserId == ownerUserId && b.AccountNumberDestino == accountNumberDestino);
    }
}
