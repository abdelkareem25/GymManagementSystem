using GYMManagementSystem.Context;
using GYMManagementSystem.Entites;
using GYMManagementSystem.Repositores.Interfaces;

namespace GYMManagementSystem.Repositores.Classes
{
    public class MemberShipRepository : GenericRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GYM_DbContext _context;

        public MemberShipRepository(GYM_DbContext context) : base(context)
        {
            _context = context;
        }
        
    }
}
