using Microsoft.AspNetCore.Mvc;
using MVC_App.Services.Classes;
using MVC_App.Services.Interfaces;
using MVC_App.ViewModels.Member;
using MVC_App.ViewModels.Trainer;

namespace MVC_App.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            this.trainerService = trainerService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var trainers = await trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await trainerService.GetTrainerDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "This Trainer Cannot Be Found!";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel newTrainer, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(newTrainer);
            }
            var result = await trainerService.AddAsync(newTrainer, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create trainer.");
                return View(newTrainer);
            }
            TempData["SuccessMessage"] = "Trainer Created Successfully!";
            return RedirectToAction(nameof(Index));


        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var trainerToUpdate = await trainerService.GetTrainerToUpdateAsync(id, ct);
            if (trainerToUpdate is null)
            {
                TempData["ErrorMessage"] = "This Trainer Cannot Be Found!";
                return RedirectToAction(nameof(Index));
            }
            return View(trainerToUpdate);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel updatedTrainer, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedTrainer);
            }
            var result = await trainerService.UpdateTrainerAsync(id, updatedTrainer, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update trainer.");
                return View(updatedTrainer );
            }
            TempData["SuccessMessage"] = "Trainer Updated Successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var trainerToDelete = await trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainerToDelete is null)
            {
                TempData["ErrorMessage"] = "This Trainer Cannot Be Found!";
                return RedirectToAction(nameof(Index));
            }
            return View(trainerToDelete);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await trainerService.DeleteTrainerAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete trainer.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Trainer Deleted Successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
