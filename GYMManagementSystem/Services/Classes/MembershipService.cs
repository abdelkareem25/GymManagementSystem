using AutoMapper;
using GYMManagementSystem.Entites;
using GYMManagementSystem.Repositores.Interfaces;
using GYMManagementSystem.Services.Interfaces;
using GYMManagementSystem.ViewModels.Memberships;

namespace GYMManagementSystem.Services.Classes
{
    public class MembershipService :  IMembershipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;

        public MembershipService(IMemberShipRepository memberShipRepository, IMapper mapper)
        {
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _memberShipRepository.GetAllMembershipsWithMemberWithPlanAsync(ct: ct);
            return memberships.Select(m => _mapper.Map<MembershipViewModel>(m));
        }
    }
}
