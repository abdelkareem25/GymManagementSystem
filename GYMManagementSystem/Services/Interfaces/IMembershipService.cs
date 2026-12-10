using GYMManagementSystem.ViewModels.Memberships;

namespace GYMManagementSystem.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDwonAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDwonAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync(CreateMembershipViewModel model , CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default);
    }
}
