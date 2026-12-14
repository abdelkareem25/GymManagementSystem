using GYMManagementSystem.ViewModels.Members;

namespace GYMManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsByIdAsync(int id,  CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
        Task<bool> GetMemberToUpdate(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel member, CancellationToken ct = default);
        Task<string?> GetMemberPictureAsync(int memberId, CancellationToken ct = default);
    }
}
