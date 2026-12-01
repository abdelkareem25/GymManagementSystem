using Microsoft.AspNetCore.Mvc;

namespace GYMManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
