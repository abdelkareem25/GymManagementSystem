using GYMManagementSystem.Context;
using GYMManagementSystem.Entites;
using GYMManagementSystem.Repositores.Interfaces;

namespace GYMManagementSystem.Repositores.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private readonly GYM_DbContext context;

        public TrainerRepository(GYM_DbContext context) : base(context)
        {
            this.context = context;
        }

    }
}
