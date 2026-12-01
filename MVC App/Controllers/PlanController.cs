using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_App.Context;
using MVC_App.Entities;
using MVC_App.Models;
using MVC_App.Repositories.Classes;
using MVC_App.Repositories.Interfaces;
using MVC_App.ViewModels.Plan;
using System.Diagnostics;

namespace MVC_App.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepository;
        private readonly IMembershipRepository membershipRepository;

        public PlanController(IPlanRepository planRepository , IMembershipRepository membershipRepository)
        {
            this.planRepository = planRepository;
            this.membershipRepository = membershipRepository;
        }
        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index()
        {
            var plans = await planRepository.GetAllAsync();
            var PlanVM = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays , 
                Price = p.Price,
                IsActive = p.IsActive
            });

            return View(PlanVM);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default )
        {
            var plan = await planRepository.GetByIdAsync(id , ct);
            if (plan is null || !plan.IsActive)
            {
                //error message 
                return RedirectToAction(nameof(Index));
            }
            var HasMemberships = await membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships)
            {
                //error message 
                return RedirectToAction(nameof(Index));
            }

            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };

            return View(PlanVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id ,EditPlanViewModel plan , CancellationToken ct = default)
        {
            var planDB = await planRepository.GetByIdAsync(id);
            if (planDB is null || !planDB.IsActive)
            {
                //error message 
                return RedirectToAction(nameof(Index));
            }
            var HasMemberships = await membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships)
            {
                //error message 
                return RedirectToAction(nameof(Index));
            }

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateTime.Now;

            var result = await planRepository.UpdateAsync(ct);

            if (result >0)
            {
                //success message 
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Failed to update plan , try again later...");
            return View(plan);

            

        }
    }
}
