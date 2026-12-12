using Microsoft.EntityFrameworkCore;
using MVC_App.Context;
using MVC_App.Entities;
using MVC_App.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_App.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Plans.AsNoTracking().ToListAsync();
        }

        public async Task<Plan?> GetByIdAsync(int id , CancellationToken ct = default)
        {
            return await dbContext.Plans.FindAsync([id] , ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
           

        }
        public async Task<bool> AnyAsync(Expression<Func<Plan, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Plans.AnyAsync(expression);
        }
    }
}
