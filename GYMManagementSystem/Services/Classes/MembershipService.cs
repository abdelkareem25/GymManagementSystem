using AutoMapper;
using GYMManagementSystem.Entites;
using GYMManagementSystem.Repositores.Interfaces;
using GYMManagementSystem.Services.Interfaces;
using GYMManagementSystem.ViewModels.Memberships;

namespace GYMManagementSystem.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;
        private readonly IPlanRepo _planRepo;
        private readonly IMemberRepository _memberRepository;

        public MembershipService(IMemberShipRepository memberShipRepository, IMapper mapper , IPlanRepo planRepo , IMemberRepository memberRepository)
        {
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
            _planRepo = planRepo;
            _memberRepository = memberRepository;
        }

        public async Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var membership = await _memberShipRepository.FirstOrDefault(m=>m.MemberId==memberId && m.EndDate>now,trackChanges: true,ct: ct);
            if (membership is null) return false;
            int affectedRows;
            if(membership.StartDate > now)
            {
                affectedRows = await _memberShipRepository.DeleteAsync(membership, ct);
            }
            else
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;
                affectedRows = await _memberShipRepository.UpdateAsync(ct);
            }
            return affectedRows > 0;
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            if(!await _memberRepository.AnyAsync(m => m.Id == model.MemberId , ct))
                return false;        
            var plan = await _planRepo.GetPlanByIdAsync(model.MemberId,ct);
            if(plan is null || !plan.IsActive) return false;
            var now = DateTime.Now;
            var startDate = model.StartDate ?? now;
            if(startDate.Date <  now.Date) return false;
            var latestEndDate = await _memberShipRepository.GetLatestEndDateAsync(model.MemberId, now, ct);
            if(latestEndDate.HasValue && startDate <latestEndDate.Value )
                startDate = latestEndDate.Value;
            var entity = new MemberShip
            {
                Id = model.MemberId,
                PlanId = model.PlanId,
                CreatedAt = now,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)

            };
            return await _memberShipRepository.AddAsync(entity,ct)>0;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _memberShipRepository.GetAllMembershipsWithMemberWithPlanAsync(ct: ct);
            return memberships.Select(m => _mapper.Map<MembershipViewModel>(m));
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDwonAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberShipRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(member);

        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDwonAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var plans = await _memberShipRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
