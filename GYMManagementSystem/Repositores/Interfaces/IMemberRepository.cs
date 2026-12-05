using GYMManagementSystem.Entites;
using System.Linq.Expressions;

namespace GYMManagementSystem.Repositores.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member> FirstOrDefault(Expression<Func<Member, bool>> predicate,bool trackChanges=false, CancellationToken ct = default);
        Task<Member?> GetMemberWithCurentOrUpCommingAsync(int id, DateTime now, CancellationToken ct = default);
        Task<Member> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Member member, CancellationToken ct = default);
        Task<bool> AnyAsync (Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
