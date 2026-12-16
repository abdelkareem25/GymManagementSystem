using GYMManagementSystem.Entites;
using GYMManagementSystem.Repositores.Interfaces;
using GYMManagementSystem.Services.Interfaces;
using GYMManagementSystem.ViewModels;

namespace GYMManagementSystem.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IPlanRepo _planRepository;
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;

        public AnalyticsService(IPlanRepo planRepository, 
            IGenericRepository<Member> memberRepository ,
            IGenericRepository<Trainer> trainerRepository)
        {
            _planRepository = planRepository;
            _memberRepository = memberRepository;
            _trainerRepository = trainerRepository;
            // need to inject other repositories for sessions
        }
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var activePlans = await _planRepository.GetAllAsync(p=>p.IsActive, ct);
            return new AnalyticsViewModel
            {
                TotalMembers = await _memberRepository.CountAsync(ct: ct),
                TotalTrainers = await _trainerRepository.CountAsync(ct: ct),
                ActiveMembers = await _memberRepository.CountAsync(m => m.MemberShips.Any(m=>m.StartDate<=now&&m.EndDate>now), ct: ct),
                ActivePlans = activePlans.Count(),
                UpcomingSessions = 0 ,// Placeholder for upcoming sessions count, implement logic to fetch upcoming sessions
                CompletedSessions = 0 ,// Placeholder for completed sessions count, implement logic to fetch completed sessions

            };
        }
        
    }
}
