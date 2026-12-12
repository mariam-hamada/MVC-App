using MVC_App.Entities;
using System.Linq.Expressions;

namespace MVC_App.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Trainer entity, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default);
        Task<Trainer?> GetFirstOrDefault(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Trainer entity, CancellationToken ct = default);
    }
}
