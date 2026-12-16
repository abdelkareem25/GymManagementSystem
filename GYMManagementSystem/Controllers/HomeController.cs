using GYMManagementSystem.Models;
using GYMManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GYMManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger _logger;
        private readonly IAnalyticsService _analyticsService;

        public HomeController(ILogger logger , IAnalyticsService analyticsService)
        {
            _logger = logger;
            _analyticsService = analyticsService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var VM = await _analyticsService.GetAnalyticsDataAsync(ct);
            return View(VM);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
