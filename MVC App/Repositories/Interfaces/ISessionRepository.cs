using MVC_App.Entities;
using System.Linq.Expressions;

namespace MVC_App.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        public new  Task<IEnumerable<Session>> GetAllAsync(CancellationToken ct = default);
        public new  Task<Session?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
