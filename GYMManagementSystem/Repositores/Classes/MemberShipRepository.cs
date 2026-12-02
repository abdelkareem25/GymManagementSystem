using GYMManagementSystem.Context;
using GYMManagementSystem.Entites;
using GYMManagementSystem.Repositores.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMManagementSystem.Repositores.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GYM_DbContext _context;

        public MemberShipRepository(GYM_DbContext context)
        {
            _context = context;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.MemberShips.AnyAsync(predicate, ct);
        }
    }
}
