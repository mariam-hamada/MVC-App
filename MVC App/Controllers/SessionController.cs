using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_App.Services.Interfaces;
using MVC_App.ViewModels.Session;

namespace MVC_App.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }

        private async Task LoadTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await sessionService.GetTrainersForSelectAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await sessionService.GetSessionDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "This Session Cannot Be Found!";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            await LoadTrainersAsync(ct);
            var model = new CreateSessionViewModel
            {
                StartDate = DateTime.Now.AddHours(1),
                EndDate = DateTime.Now.AddHours(2)
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel newSession, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainersAsync(ct);
                return View(newSession);
            }

            var result = await sessionService.AddAsync(newSession, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create session. Check dates or trainer schedule conflict.");
                await LoadTrainersAsync(ct);
                return View(newSession);
            }

            TempData["SuccessMessage"] = "Session Created Successfully!";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var sessionToUpdate = await sessionService.GetSessionToUpdateAsync(id, ct);
            if (sessionToUpdate is null)
            {
                TempData["ErrorMessage"] = "This Session Cannot Be Found or Cannot Be Edited!";
                return RedirectToAction(nameof(Index));
            }

            await LoadTrainersAsync(ct);
            return View(sessionToUpdate);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel updatedSession, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainersAsync(ct);
                return View(updatedSession);
            }

            var result = await sessionService.UpdateSessionAsync(id, updatedSession, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update session. Check dates or trainer schedule conflict.");
                await LoadTrainersAsync(ct);
                return View(updatedSession);
            }

            TempData["SuccessMessage"] = "Session Updated Successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var sessionToDelete = await sessionService.GetSessionDetailsAsync(id, ct);
            if (sessionToDelete is null)
            {
                TempData["ErrorMessage"] = "This Session Cannot Be Found!";
                return RedirectToAction(nameof(Index));
            }
            return View(sessionToDelete);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await sessionService.DeleteSessionAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete session (ongoing sessions cannot be deleted).";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Session Deleted Successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
