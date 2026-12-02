using GYMManagementSystem.Entites;
using System.Linq.Expressions;

namespace GYMManagementSystem.Repositores.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
       
    
    }
}
