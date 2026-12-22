using MVC_App.Entities;
using System.Linq.Expressions;
using AutoMapper;

namespace MVC_App.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
