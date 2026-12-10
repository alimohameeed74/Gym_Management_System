using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Memberships;
using Gym_Management_System.ViewModels.Sessions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_Management_System.Controllers
{
    public class SessionsController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionsController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        public async Task<IActionResult> Index()
        {
            var sessions = await _sessionService.GellAllSessionsAsync();
            return View(sessions);
        }

        public async Task<IActionResult> Details(int id,CancellationToken ct = default)
        {
            var session = await _sessionService.GellSessionByIdAsync(id, ct);
            if(session is null)
            {
                TempData["ErrorMessage"] = "Can't Find Session.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return View(session);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GellSessionByIdAsync(id,ct);
            if(session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return View(session);
            }
        }


        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> ConfirmedDelete(int id, CancellationToken ct = default)
        {
            var result = await _sessionService.DeleteAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Session Deleted Successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Can't Delete Session.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Create (CancellationToken ct = default)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerListAsync(ct),"Id","Name");
            return View(new CreateSessionViewModel
            {
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddHours(1)
            });
        }

        [HttpPost]
        [ActionName("Create")]
        public async Task<IActionResult> ConfirmedCreate (CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "Can't Create Session.");
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerListAsync(ct), "Id", "Name");
                return View(model);
            }
            var newSession = new Session
            {
                Capacity = model.Capacity,
                Description = model.Description,
                TrainerId = model.TrainerId,
                CreatedAt = DateTime.Now,
                StartDate = model.StartDate ?? DateTime.Now,
                EndDate = (model.EndDate ?? DateTime.Now.AddHours(1))
            };

            var result = await _sessionService.AddAsync(newSession, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Session Create Successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Can't Create Session.";

            }
            return RedirectToAction(nameof(Index));
            

        }
    }
}
