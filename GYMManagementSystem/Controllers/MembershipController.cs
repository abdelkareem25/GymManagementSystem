using GYMManagementSystem.Services.Interfaces;
using GYMManagementSystem.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GYMManagementSystem.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct: ct);
            return View(memberships);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int memberId ,CancellationToken ct)
        {
            await PopulateDropDownList(ct);
            return View(new CreateMembershipViewModel() {MemberId = memberId ,StartDate = DateTime.Today });
        }

        private async Task PopulateDropDownList(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDwonAsync(ct), "Id" , "Name");
            ViewBag.members = new SelectList(await _membershipService.GetMembersForDropDwonAsync(ct), "Id", "Name");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model,CancellationToken ct)
        {
            if(!ModelState.IsValid)
            {
                await PopulateDropDownList(ct);
                return View(model);
            }
            var result = await _membershipService.CreateMembershipAsync(model,ct);
            if(result)
            {
                TempData["SuccessMeesage"] = "Membership Created Successfuly.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Can not Create Membership.");
                await PopulateDropDownList(ct);
                return View(model);
            }
        }

        public async Task<IActionResult> Cancel(CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(1, ct);
            if(result)
            {
                TempData["SuccessMeesage"] = "Membership Cancelled Successfuly.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Can not Cancel Membership.";
                return RedirectToAction(nameof(Index));
            }

        }
    }
}
