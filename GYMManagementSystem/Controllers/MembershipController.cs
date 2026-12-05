using GYMManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GYMManagementSystem.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
