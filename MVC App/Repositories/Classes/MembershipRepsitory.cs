using Microsoft.EntityFrameworkCore;
using MVC_App.Context;
using MVC_App.Entities;
using MVC_App.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_App.Repositories.Classes
{
    public class MembershipRepsitory : IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepsitory( GymDbContext dbContext )
        {
            this.dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Memberships.AnyAsync(expression);
        }
    }
}
