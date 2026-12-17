using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Memberships;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_Management_System.Controllers
{
    [Authorize]
    public class MembershipController:Controller
    {
        private readonly IMembershipService _membershipService;
        private readonly IPlanService _planService;

        public MembershipController(IMembershipService membershipService,
            IPlanService planService)
        {
            _membershipService = membershipService;
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId, int planId,CancellationToken ct = default)
        {
            var result = await _membershipService.DeleteAsync(memberId, planId, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership Deleted Successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Can't Delete Membership.";
            }
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Create (CancellationToken ct = default)
        {
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownList(ct),"Id","Name");
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownList(ct), "Id", "Name");
            return View(new CreateMembershipViewModel
            {
                StartDate = DateTime.Today
            });
        }

        [HttpPost]
        [ActionName("Create")]
        public async Task<IActionResult> ConfirmedCreate (CreateMembershipViewModel model, CancellationToken ct = default)
        {

            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "Can't Create Membership.");
                ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownList(ct), "Id", "Name");
                ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownList(ct), "Id", "Name");
                return View(model);
            }
            var plan = await _planService.GetPlanDetailsAsync(model.PlanId, ct);
            var newMembership = new Membership
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                CreatedAt = DateTime.Now,
                StartDate = model.StartDate ?? DateTime.Today,
                EndDate = (model.StartDate ?? DateTime.Today)
                .AddDays(plan!.DurationDays),
            };
   
            var result = await _membershipService.AddAsync(newMembership, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Membership Created Successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Can't Create Membership.";
            }
           
            return RedirectToAction(nameof(Index));
        }


    }
}
