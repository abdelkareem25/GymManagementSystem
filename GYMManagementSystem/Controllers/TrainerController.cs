using GYMManagementSystem.Services.Interfaces;
using GYMManagementSystem.ViewModels.Trainers;
using Microsoft.AspNetCore.Mvc;

namespace GYMManagementSystem.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _trainerService.CreateTrainerAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create Trainer. Please ensure the Trainer is at least 18 years old and that the email and phone number are unique.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Trainer created successfully.";
            return RedirectToAction("Index");
            
        }


        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var trainerDetails = await _trainerService.GetTrainerDetailsByIdAsync(id, ct);
            if (trainerDetails == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = "Trainer details retrieved successfully.";
            return View(trainerDetails);
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var trainerDetails = await _trainerService.GetTrainerDetailsByIdAsync(id, ct);
            if (trainerDetails == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction("Index");
            }
            return View(trainerDetails);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _trainerService.DeleteTrainerAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete trainer.";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = "Trainer deleted successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id, CancellationToken ct = default)
        {
            var trainerDetails = await _trainerService.GetTrainerDetailsByIdAsync(id, ct);
            if (trainerDetails == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _trainerService.UpdateTrainerAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update trainer. Please ensure the trainer is at least 18 years old and that the email and phone number are unique.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Trainer updated successfully.";
            return RedirectToAction("Index");
        }



    }
}
