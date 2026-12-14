using MVC_App.Entities;
using System.Linq.Expressions;

namespace MVC_App.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        Task<bool> AnyAsync(Expression<Func<Session, bool>> expression, CancellationToken ct = default);
        Task<IEnumerable<Session>> GetAllAsync(CancellationToken ct = default);
        Task<Session?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Session entity, CancellationToken ct = default);
        Task<Session?> GetFirstOrDefault(Expression<Func<Session, bool>> exp, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Session entity, CancellationToken ct = default);
    }
}
