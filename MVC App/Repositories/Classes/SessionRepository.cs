using Microsoft.EntityFrameworkCore;
using MVC_App.Context;
using MVC_App.Entities;
using MVC_App.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_App.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session> , ISessionRepository
    {
        private readonly GymDbContext dbContext;
        public SessionRepository(GymDbContext dbContext) : base(dbContext)  
        {
            this.dbContext = dbContext;
        }

        public new async Task<IEnumerable<Session>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Sessions
                .Include(s => s.Trainer)
                .AsNoTracking()
                .OrderByDescending(s => s.StartDate)
                .ToListAsync(ct);
        }

        public new async Task<Session?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Sessions
                .Include(s => s.Trainer)
                .FirstOrDefaultAsync(s => s.Id == id, ct);
        }

    }
}
