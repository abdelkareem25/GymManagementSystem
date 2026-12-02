using AutoMapper;
using GYMManagementSystem.Repositores.Interfaces;
using GYMManagementSystem.Services.Interfaces;
using GYMManagementSystem.ViewModels.Members;

namespace GYMManagementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            var mappedMembers = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return mappedMembers;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsByIdAsync(int id, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetMemberWithCurentOrUpCommingAsync(id,now,ct);
            if (member == null) return null;
            var mappedMember = _mapper.Map<MemberDetailsViewModel>(member);
            var membership = member.MemberShips.FirstOrDefault();
            if (membership != null)
            {
                mappedMember.MembershipStatus = membership.EndDate >= now ? "Active" : "Expired";
            }
            else
            {
                mappedMember.MembershipStatus = "No Membership";
            }
            return mappedMember;
        }
    }
}
