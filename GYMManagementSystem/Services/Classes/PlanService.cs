using GYMManagementSystem.Repositores.Interfaces;
using GYMManagementSystem.Services.Interfaces;
using GYMManagementSystem.ViewModels.Plans;

namespace GYMManagementSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private IPlanRepo _planRepo;
        private IMemberShipRepository _membershipRepo;
        public PlanService(IPlanRepo planRepo, IMemberShipRepository membershipRepo)
        {
            _planRepo = planRepo;
            _membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllPlansAsync();
            return plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                Name = p.Name,
                IsActive = p.IsActive

            }).OrderBy(p=>p.DurationDays);


        }

        

        public async Task<bool> UpdatePlan(int id, UpdatePlanViewModel updatePlanView, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return false;
            if (await _membershipRepo.AnyAsync(a => a.PlanId == id && a.EndDate > DateTime.Now, ct))
                return false;
            plan.DurationDays = updatePlanView.DurationDay;
            plan.Description = updatePlanView.Description;
            plan.Price = updatePlanView.Price;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepo.UpdateAsync(ct)>0;
        }

        public async Task<UpdatePlanViewModel?> UpdatePlanAsync(int planId, CancellationToken ct)
        {

            var plan = await _planRepo.GetPlanByIdAsync(planId, ct);
            if (plan is null || !plan.IsActive) return null;

            if (await _membershipRepo.AnyAsync(a => a.PlanId == planId && a.EndDate > DateTime.Now, ct))
                return null;

            return new UpdatePlanViewModel()
            {
                Description = plan.Description,
                DurationDay = plan.DurationDays,
                PlanName = plan.Name,
                Price = plan.Price
            };
        }
        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetPlanByIdAsync(id, ct);
            if (plan is null || await _membershipRepo.AnyAsync(a => a.PlanId == id && a.EndDate > DateTime.Now, ct)) return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepo.UpdateAsync(ct) > 0;
        }
    }
}
