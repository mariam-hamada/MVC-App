using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using MVC_App.Services.Interfaces;

namespace MVC_App.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        public async Task<IActionResult> Details (int id , CancellationToken ct = default)
        {
            var result = await memberService.GetMemberDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "This Member Cannot Be Found!";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
    }
}
