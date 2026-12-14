using Microsoft.EntityFrameworkCore;
using MVC_App.Context;
using MVC_App.Entities;
using MVC_App.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_App.Repositories.Classes
{
    public class SessionRepository : ISessionRepository
    {
        private readonly GymDbContext dbContext;
        public SessionRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<int> AddAsync(Session entity, CancellationToken ct = default)
        {
            await dbContext.Sessions.AddAsync(entity, ct);
            return await SaveAsync(ct);
        }
        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Sessions.AnyAsync(expression, ct);
        }
        public async Task<int> DeleteAsync(Session entity, CancellationToken ct = default)
        {
            dbContext.Sessions.Remove(entity);
            return await SaveAsync(ct);
        }
        public async Task<IEnumerable<Session>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Sessions
                .Include(s => s.Trainer)
                .AsNoTracking()
                .OrderByDescending(s => s.StartDate)
                .ToListAsync(ct);
        }
        public async Task<Session?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Sessions
                .Include(s => s.Trainer)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id, ct);
        }
        public async Task<Session?> GetFirstOrDefault(Expression<Func<Session, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Sessions
                .Include(s => s.Trainer)
                .FirstOrDefaultAsync(exp, ct);
        }
        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
