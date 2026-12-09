using Gym_Management_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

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
    }
}
