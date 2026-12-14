using AutoMapper;
using GYMManagementSystem.Entites;
using GYMManagementSystem.Repositores.Interfaces;
using GYMManagementSystem.Services.Interfaces;
using GYMManagementSystem.ViewModels.Members;

namespace GYMManagementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMemberShipRepository _membershipRepository;

        public MemberService(IMemberRepository memberRepository, IMapper mapper , IMemberShipRepository membershipRepository)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default)
        {
            var isOldEnough = member.DateOfBirth <= DateTime.Now.AddYears(-18);
            if (!isOldEnough) return false;
            var existingMember = await _memberRepository.AnyAsync(m => m.Email == member.Email, ct);
            if (existingMember) return false;
            if(await _memberRepository.AnyAsync(m => m.PhoneNumber == member.Phone, ct)) return false;

            var newMember = _mapper.Map<Member>(member);
            var result = await _memberRepository.AddAsync(newMember, ct) > 0;
            return result;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == id, trackChanges: true, ct: ct);
            if (member == null) return false;
            var now = DateTime.Now;
            if(await _membershipRepository.AnyAsync(ms => ms.MemberId == id && ms.EndDate > now, ct)) return false;

            return await _memberRepository.DeleteAsync(member, ct) > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var mappedMembers = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return mappedMembers;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsByIdAsync(int id, CancellationToken ct )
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

        public async Task<string?> GetMemberPictureAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetPhotoAsync(memberId, ct);
            return member;
        }

        public async Task<bool> GetMemberToUpdate(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.UpdateAsync(ct);
            if (member == null) return false;
            return true;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var existingMember = await _memberRepository.FirstOrDefault(m => m.Id == id, ct: ct);
            if (existingMember == null) return false;

           if(await _memberRepository.AnyAsync(m => m.Email == model.Email, ct));
            
            if (await _memberRepository.AnyAsync(m => m.PhoneNumber == model.Phone, ct)) return false;
            _mapper.Map(model,existingMember);
            var result = await _memberRepository.UpdateAsync(ct) > 0;
            return result;
        }
    }
}
