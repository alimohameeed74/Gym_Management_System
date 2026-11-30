using Gym_Management_System.Contexts;
using Gym_Management_System.Repositories.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_System.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlansController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
           _membershipRepository = membershipRepository;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await _planRepository.GellAll();
            var showedPlans = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Name = p.Name,
                Price= p.Price
            });
            return View(showedPlans);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetById(id, ct);
            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan not found or is currently inactive.";
                return RedirectToAction(nameof(Index));
            }
            var isPlanHasMembers = await _membershipRepository.AnyAsync(m=> 
            m.PlanId == id && DateTime.Now < m.EndDate
            , ct);
            if (isPlanHasMembers)
            {
                TempData["ErrorMessage"] = "Can't edit this plan.";
                return RedirectToAction(nameof(Index));
            }
            var _plan = new EditViewModel
            {
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Name = plan.Name,
                Price=plan.Price
            };
            return View(_plan);

        }
        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id,EditViewModel newPlan , CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(newPlan);
            }
            var plan = await _planRepository.GetById(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Can't Update Plan.";
                return RedirectToAction(nameof(Index));
            }
            var isPlanHasMembers = await _membershipRepository.AnyAsync(m =>
            m.PlanId == id && DateTime.Now < m.EndDate
            , ct);
            if (isPlanHasMembers)
            {
                TempData["ErrorMessage"] = "Can't Update Plan.";
                return RedirectToAction(nameof(Index));
            }
            plan.Description = newPlan.Description;
            plan.UpdatedAt = DateTime.Now;
            plan.DurationDays = newPlan.DurationDays;
            plan.Price = newPlan.Price;

            var result = await _planRepository.UpdateAsync(ct) > 0;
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
            var plan = await _planRepository.GetById(id, ct);
            if(plan is null || await _membershipRepository.AnyAsync(m => m.PlanId == id, ct))
            {
                TempData["ErrorMessage"] = "Can't Toggle Plan.";
                return RedirectToAction(nameof(Index));
            }
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            var result =  await _planRepository.UpdateAsync(ct) > 0;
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
