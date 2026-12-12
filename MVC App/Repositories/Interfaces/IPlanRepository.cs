using MVC_App.Entities;
using System.Linq.Expressions;

namespace MVC_App.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id ,CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Plan, bool>> expression, CancellationToken ct = default);
    }
}
