using AutoMapper;
using GYMManagementSystem.Entites;
using GYMManagementSystem.Services.Interfaces;
using GYMManagementSystem.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GYMManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachment;
        private readonly IMapper _mapper;

        public MemberController(IMemberService memberService,IAttachmentService attachment ,IMapper mapper)
        {
            _memberService = memberService;
            _attachment = attachment;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var memberDetails = await _memberService.GetMemberDetailsByIdAsync(id, ct);
            if (memberDetails == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(memberDetails);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel member, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(member);
            }
            
            var result = await _memberService.CreateMemberAsync(member, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create member. Please ensure the member is at least 18 years old and that the email and phone number are unique.");
                return View(member);
            }
            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {

            var member = await _memberService.GetMemberToUpdate(id, ct);
            if (member == null)
            { 
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(member);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel member, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(member);
            var existingMember = await _memberService.UpdateMemberAsync(id, member, ct);
            var mappedMember = _mapper.Map<Member>(member);
            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberDetails = await _memberService.GetMemberDetailsByIdAsync(id, ct);
            if (memberDetails == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(memberDetails);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete member. Member not found.";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = "Member deleted successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Picture(int Memberid, CancellationToken ct = default)
        {
            var photo = await _memberService.GetMemberPictureAsync(Memberid, ct);
            if (photo == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            else
            {
                var file = _attachment.GetFile(photo,"MembersPictures");
                if (file == null)
                {
                    TempData["ErrorMessage"] = "File not found.";
                    return RedirectToAction("Index");
                }
                return File(file.Value.stream, file.Value.contentType);
            }
        }
    }
}
