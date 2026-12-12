using MVC_App.Entities;
using System.Linq.Expressions;
using AutoMapper;

namespace MVC_App.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Member entity, CancellationToken ct = default);
        Task<bool> AnyAsync (Expression<Func<Member , bool>> exp , CancellationToken ct = default);
        Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Member entity, CancellationToken ct = default);
    }
}
