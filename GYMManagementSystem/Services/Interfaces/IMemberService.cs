using GYMManagementSystem.ViewModels.Members;

namespace GYMManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsByIdAsync(int id,  CancellationToken ct = default);
        
    
    }
}
