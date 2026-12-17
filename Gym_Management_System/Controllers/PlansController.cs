using Gym_Management_System.Contexts;
using Gym_Management_System.Repositories.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Plans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_System.Controllers
{
    [Authorize]
    public class PlansController : Controller
    {
        private readonly IPlanService _planService;
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlansController(IPlanService planService,IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planService = planService;
            _planRepository = planRepository;
           _membershipRepository = membershipRepository;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await _planService.GetAllAsync();
            
            return View(plans);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planService.GetByIdAsync(id, ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found or is currently inactive.";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);

        }
        



        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id,EditViewModel newPlan , CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(newPlan);
            }
            var plan = await _planService.GetPlanDetailsAsync(id, ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Can't Update Plan.";
                return RedirectToAction(nameof(Index));
            }
            plan.Description = newPlan.Description;
            plan.UpdatedAt = DateTime.Now;
            plan.DurationDays = newPlan.DurationDays;
            plan.Price = newPlan.Price;

            var result = await _planService.UpdateAsync(ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Fail to update plan.");
                return RedirectToAction(nameof(Index));
            }

        }

        public async Task<IActionResult>  ToggleStatus(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanDetailsAsync(id, ct);
            if(plan is null)
            {
                TempData["ErrorMessage"] = "Can't Toggle Plan.";
                return RedirectToAction(nameof(Index));
            }
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            var result =  await _planService.UpdateAsync(ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Toggeled Successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Fail to toggle plan.");
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
