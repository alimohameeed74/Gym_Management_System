using Gym_Management_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management_System.Controllers
{
    public class MembershipController:Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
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


    }
}
