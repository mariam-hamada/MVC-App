using GymManagement.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_App.Services.Interfaces;

namespace MVC_App.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService membershipService;
        public MembershipController(IMembershipService membershipService)
        {
            this.membershipService = membershipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships =await  membershipService.GetAllMembershipAsync(ct);
            return View(memberships);
        }
        private async Task PopulateCreateViewBagAsync(CancellationToken ct = default)
        {
            var members = await membershipService.GetMemberForDropDownAsync(ct);
            var plans = await membershipService.GetPlansForDropDownAsync(ct);

            ViewBag.Members = new SelectList(members, "Id", "Name");
            ViewBag.Plans = new SelectList(plans, "Id", "Name");
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            await PopulateCreateViewBagAsync(ct);
            return View(new CreateMemberShipViewModel()); 
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel createMemberShip, CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var result = await membershipService.CreateMembershipAsync(createMemberShip, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Cannot create this Membership");
            }

            await PopulateCreateViewBagAsync(ct);
            return View(createMemberShip);
        }
        [HttpPost]
        public async Task<IActionResult> Cancel(int id , CancellationToken ct = default)
        {
            var result = await membershipService.CancelMembershipAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership cancelled";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot cancel this membership";
            }
            return RedirectToAction("Index");
        }
        }

    }
