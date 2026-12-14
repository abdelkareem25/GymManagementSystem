using GYMManagementSystem.Entites;
using System.Linq.Expressions;

namespace GYMManagementSystem.Repositores.Interfaces
{
    public interface IMemberShipRepository : IGenericRepository<MemberShip>
    {
        Task<List<MemberShip>> GetAllMembershipsWithMemberWithPlanAsync(Expression<Func<MemberShip, bool>> predicate = null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default);
        
    }
}
