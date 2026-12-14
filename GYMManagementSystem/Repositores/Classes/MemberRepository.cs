using GYMManagementSystem.Context;
using GYMManagementSystem.Entites;
using GYMManagementSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GYMManagementSystem.Repositores.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GYM_DbContext _context;

        public MemberRepository(GYM_DbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Member?> GetMemberWithCurentOrUpCommingAsync(int id, DateTime now, CancellationToken ct = default)
        {
            return await _context.members
            .AsNoTracking().Include(m => m.MemberShips
            .Where(ms => ms.EndDate >= now).OrderBy(s=>s.StartDate).Take(1))
            .ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _Set.AsNoTracking().Where(m => m.Id == memberId).Select(m => m.Photo).FirstOrDefaultAsync(ct);
        }
    }
}
