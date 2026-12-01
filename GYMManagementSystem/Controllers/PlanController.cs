using GYMManagementSystem.Services.Interfaces;
using GYMManagementSystem.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;

namespace GYMManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        
        
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService )
        {
            _planService = planService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var planService =await _planService.GetAllPlanAsync();
            return View(planService);
        }

        #region MyRegion
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id,CancellationToken ct)
        {
            if (id <= 0)
            {
                return RedirectToAction("Index");
            }
            var plan = await _planService.UpdatePlanAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMesseage"] = "Plan Cant Be Editable";
                return RedirectToAction("Index");
            }
            
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id ,UpdatePlanViewModel updatePlanView, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updatePlanView);
            
            var Result = await _planService.UpdatePlan(id, updatePlanView, ct);
            if (!Result)
            {
                TempData["ErrorMessage"] = "This Plan has Membership";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Plan Updated successfuly";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "This Plan has Membership";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = "Plan Status Updated successfuly";
            return RedirectToAction("Index");
        }
    }
}
