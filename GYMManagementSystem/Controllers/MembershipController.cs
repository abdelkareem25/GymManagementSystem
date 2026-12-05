using Microsoft.AspNetCore.Mvc;

namespace GYMManagementSystem.Controllers
{
    public class MembershipController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
