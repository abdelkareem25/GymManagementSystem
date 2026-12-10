using GYMManagementSystem.Context;
using GYMManagementSystem.Entites;
using GYMManagementSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMManagementSystem.Repositores.Classes
{
    public class MemberShipRepository : GenericRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GYM_DbContext _context;

        public MemberShipRepository(GYM_DbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<MemberShip>> GetAllMembershipsWithMemberWithPlanAsync(Expression<Func<MemberShip, bool>> predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _context.MemberShips.AsNoTracking().Include(m => m.Member).Include(m => m.Plan);
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _context.MemberShips.Where(m => m.MemberId == memberId && m.EndDate > now).MaxAsync(m =>(DateTime?)m.EndDate,ct);
        }
    }
}
