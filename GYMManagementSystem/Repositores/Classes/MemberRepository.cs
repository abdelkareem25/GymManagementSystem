using GYMManagementSystem.Context;
using GYMManagementSystem.Entites;
using GYMManagementSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMManagementSystem.Repositores.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GYM_DbContext _context;

        public MemberRepository(GYM_DbContext context)
        {
            _context = context;
        }

        public async Task<Member> FirstOrDefault(Expression<Func<Member, bool>> predicate, bool trackChanges = false, CancellationToken ct = default)
        {
            IQueryable<Member> query = trackChanges ? _context.members.AsTracking() : _context.members.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct); 
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _context.members.ToListAsync(ct);
        }

        public async Task<Member> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.members.FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<Member?> GetMemberWithCurentOrUpCommingAsync(int id, DateTime now, CancellationToken ct = default)
        {
            return await _context.members
            .AsNoTracking().Include(m => m.MemberShips
            .Where(ms => ms.EndDate >= now).OrderBy(s=>s.StartDate).Take(1))
            .ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
        }
    }
}
