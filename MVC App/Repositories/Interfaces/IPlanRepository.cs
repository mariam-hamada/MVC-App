using MVC_App.Entities;
using System.Linq.Expressions;

namespace MVC_App.Repositories.Interfaces
{
    public interface IPlanRepository : IGenericRepository<Plan>
    {

        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? exp, CancellationToken ct = default);
    }  
}
