using GYMManagementSystem.Repositores.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GYMManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        
        private IPlanRepo _planRepo;
        private IMembershipRepo _membershipRepo;
        public PlanController(IPlanRepo planRepo , IMembershipRepo membershipRepo)
        {
            _planRepo = planRepo;
            _membershipRepo = membershipRepo;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await _planRepo.GetAllPlansAsync();
            return View(plans);
        }

        #region MyRegion
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id,CancellationToken ct)
        {
            if (id <= 0)
            {
                return RedirectToAction("Index");
            }
            var plan = await _planRepo.GetPlanByIdAsync(id, ct);
            if (plan == null)
            {
                return RedirectToAction("Index");
            }
            if(plan.IsActive == false)
            {
                return RedirectToAction("Index");
            }
            // Active membership
            var isActiveMembership = await _membershipRepo.AnyAsync(m=>m.PlanId == id && m.EndDate > DateTime.Now , ct);
            if (!isActiveMembership)
            {
                return RedirectToAction("Index");
            }

            return View(plan);
        }
        #endregion
    }
}
