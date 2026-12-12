using MVC_App.Entities;
using System.Linq.Expressions;

namespace MVC_App.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        Task<bool> AnyAsync(Expression<Func<Session, bool>> expression, CancellationToken ct = default);
    }
}
