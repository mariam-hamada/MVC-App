using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_App.Context;
using MVC_App.Entities;
using MVC_App.Models;
using MVC_App.Repositories.Classes;
using MVC_App.Repositories.Interfaces;
using MVC_App.Services.Interfaces;
using MVC_App.ViewModels.Plan;
using System.Diagnostics;

namespace MVC_App.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }
        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plansVM = await planService.GetAllPlanAsync(ct);

            return View(plansVM);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default )
        {
            var planVM = await planService.GetPlanToUpdateAsync(id, ct);
            if (planVM is null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot Be Updated!";
                return RedirectToAction(nameof(Index));
            }
            return View(planVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id ,EditPlanViewModel plan , CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(plan);
            }
            var result = await planService.UpdatePlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully!";
                return RedirectToAction(nameof(Index));
            }
            else 
            {
                ModelState.AddModelError(string.Empty, "Failed to update plan , try again later...");
                return View(plan);
            }

        }

        public async Task<IActionResult> ToggleStatus(int id  , CancellationToken ct = default)
        {
            var result = await planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Updated Successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update plan status , try again later...";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
