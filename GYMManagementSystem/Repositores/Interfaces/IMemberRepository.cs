using GYMManagementSystem.Entites;
using System.Linq.Expressions;

namespace GYMManagementSystem.Repositores.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithCurentOrUpCommingAsync(int id, DateTime now, CancellationToken ct = default);
        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
