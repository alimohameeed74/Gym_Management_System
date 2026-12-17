using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Services.Classes;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Members;
using Gym_Management_System.ViewModels.Trainers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Gym_Management_System.Controllers
{
    [Authorize]
    public class TrainersController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainersController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        public async Task<IActionResult> Index()
        {
            var trainers = await _trainerService.GetAllAsync();
            return View(trainers);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetByIdAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel trainer, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(trainer);
            var result = await _trainerService.AddAsync(trainer, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Added Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Email or Phone Exists or Trainer is not old enough";
                return RedirectToAction(nameof(Index));
            }
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetByIdAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Can't Delete Trainer";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _trainerService.DeleteAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Can't Delete Trainer";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["SuccessMessage"] = "Trainer Deleted Successfully";
                return RedirectToAction(nameof(Index));
            }
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerDetailsToUpdateByIdAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Can't Edit Trainer";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return View(trainer);
            }
        }

        [HttpPost, ActionName("Edit")]

        public async Task<IActionResult> ConfirmedEdit([FromRoute] int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(model);
            var trainer = await _trainerService.GetTrainerDetailsByIdAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Can't Edit Trainer.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                trainer.Email = model.Email;
                trainer.Phone = model.Phone;
                trainer.Address.BuildingNumber = model.BuildingNumber;
                trainer.Address.City = model.City;
                trainer.Address.Street = model.Street;
                trainer.Specialization = model.Specialization;
                trainer.UpdatedAt = DateTime.Now;
                var result = await _trainerService.EditAsync(trainer, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Trainer Updated Successfully.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["ErrorMessage"] = "Can't Edit Trainer, Email or Phone Exists.";
                    return RedirectToAction(nameof(Index));
                }

            }
        }
    }
}
