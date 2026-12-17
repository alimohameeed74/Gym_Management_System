using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management_System.Controllers
{
    [Authorize]
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberByIdAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create (CreateMemberViewModel member,CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(member);
            var result = await _memberService.AddAsync(member, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Member Added Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Email or Phone Exists or Member is not old enough";
                return RedirectToAction(nameof(Index));

            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberByIdAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Can't Delete Member";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _memberService.DeleteAsync(id, ct);
            if(!result)
            {
                TempData["ErrorMessage"] = "Can't Delete Member";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
                return RedirectToAction(nameof(Index));
            }
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDetailsToUpdateByIdAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Can't Edit Member";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return View(member);
            }
        }

        [HttpPost, ActionName("Edit")]

        public async Task<IActionResult> ConfirmedEdit([FromRoute] int id,UpdateMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(model);
            var member = await _memberService.GetMemberDetailsByIdAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Can't Edit Member.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                member.Email = model.Email;
                member.Phone = model.Phone;
                member.Address.BuildingNumber = model.BuildingNumber;
                member.Address.City = model.City;
                member.Address.Street = model.Street;
                member.UpdatedAt = DateTime.Now;
                var result = await _memberService.EditAsync(member, ct);
                if(result)
                {
                    TempData["SuccessMessage"] = "Member Updated Successfully.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["ErrorMessage"] = "Can't Edit Member, Email or Phone Exists.";
                    return RedirectToAction(nameof(Index));
                }

            }
        }
    }
}
