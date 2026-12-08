using MVC_App.Entities;

namespace MVC_App.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
