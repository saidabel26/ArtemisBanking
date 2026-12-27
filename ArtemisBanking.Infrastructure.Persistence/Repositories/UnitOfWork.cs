using ArtemisBanking.Infrastructure.Persistence.Contexts;

namespace ArtemisBanking.Infrastructure.Persistence.Repositories
{
    internal class UnitOfWork : Core.Domain.Interfaces.IUnitOfWork
    {
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context) => _context = context;
        public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
