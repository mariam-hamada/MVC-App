using Microsoft.EntityFrameworkCore;
using MVC_App.Context;
using MVC_App.Entities;
using MVC_App.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_App.Repositories.Classes
{
    public class MembershipRepsitory : GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepsitory( GymDbContext dbContext ) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? exp, CancellationToken ct = default)
        {
            return exp is null?
                await dbContext.Memberships.Include(m => m.Member).Include(m => m.Plan).ToListAsync(ct) 
                :
                await dbContext.Memberships.Where(exp).Include(m => m.Member).Include(m => m.Plan).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await dbContext.Memberships.Where(M => M.MemberId == memberId && M.EndDate > now).MaxAsync(M => (DateTime?) M.EndDate , ct);
        }
    }
}
