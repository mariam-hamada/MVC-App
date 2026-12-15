using Microsoft.EntityFrameworkCore;
using MVC_App.Context;
using MVC_App.Entities;
using MVC_App.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_App.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        private readonly GymDbContext dbContext;

        public PlanRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? exp, CancellationToken ct = default)
        {
            return exp is null ?
                 await dbContext.Plans.AsNoTracking().ToListAsync(ct)
                 :
                 await dbContext.Plans.AsNoTracking().Where(exp).ToListAsync(ct);
        }
    }
}
