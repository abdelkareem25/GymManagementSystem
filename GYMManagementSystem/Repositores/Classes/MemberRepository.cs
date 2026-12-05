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

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _context.members.Add(member);
            return await SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
           return await _context.members.AsNoTracking().AnyAsync(predicate, ct);
        }

        public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var member = _context.members.FirstOrDefault(m => m.Id == id);
            if (member == null) return Task.FromResult(false);
            _context.members.Remove(member);
            return _context.SaveChangesAsync(ct).ContinueWith(t => t.Result > 0);
        }

        public async Task<Member> FirstOrDefault(Expression<Func<Member, bool>> predicate, bool trackChanges = false, CancellationToken ct = default)
        {
            IQueryable<Member> query = trackChanges ? _context.members.AsTracking() : _context.members.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct); 
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _context.members.ToListAsync(ct);
        }

        public async Task<Member> GetByIdAsync(int id, CancellationToken ct = default)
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

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveChangesAsync(ct);
        }

        private async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
