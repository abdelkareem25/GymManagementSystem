using GYMManagementSystem.ViewModels.Plans;

namespace GYMManagementSystem.Services.Interfaces
{
    public interface IPlanService
    {

        Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default);
        Task<UpdatePlanViewModel?> UpdatePlanAsync(int planId,CancellationToken ct = default);
        Task<bool> UpdatePlan(int id, UpdatePlanViewModel updatePlan, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
