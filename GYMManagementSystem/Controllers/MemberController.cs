using GYMManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GYMManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var memberDetails = await _memberService.GetMemberDetailsByIdAsync(id, ct);
            if (memberDetails == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(memberDetails);
        }
    }
}
