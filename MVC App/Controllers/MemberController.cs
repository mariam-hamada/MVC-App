using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using MVC_App.Services.Interfaces;
using MVC_App.ViewModels.Member;

namespace MVC_App.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;
        private readonly IAttachmentService attachmentService;

        public MemberController(IMemberService memberService , IAttachmentService attachmentService)
        {
            this.memberService = memberService;
            this.attachmentService = attachmentService;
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

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(newMember);
            }
            var result = await memberService.AddAsync(newMember, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create member.");
                return View(newMember);
            }
            TempData["SuccessMessage"] = "Member Created Successfully!";
           return RedirectToAction(nameof(Index));


        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var memberToUpdate = await memberService.GetMemberToUpdateAsync(id, ct);
            if (memberToUpdate is null)
            {
                TempData["ErrorMessage"] = "This Member Cannot Be Found!";
                return RedirectToAction(nameof(Index));
            }
            return View(memberToUpdate);
        }

        [HttpPost]   
        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel updatedMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedMember);
            }
            var result = await memberService.UpdateMemberAsync(id,updatedMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member.");
                return View(updatedMember);
            }
            TempData["SuccessMessage"] = "Member Updated Successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberToDelete = await memberService.GetMemberDetailsAsync(id, ct);
            if (memberToDelete is null)
            {
                TempData["ErrorMessage"] = "This Member Cannot Be Found!";
                return RedirectToAction(nameof(Index));
            }
            return View(memberToDelete);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await memberService.DeleteMemberAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete member.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Member Deleted Successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult>Picture(int id , CancellationToken ct = default)
        {
            var photo = await memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();

            var file = attachmentService.GetFile(photo, "MembersPhoto");
            if (file is null) return NotFound();
            return File(file.Value.stream, file.Value.ContentType);
        } 
    }
}
