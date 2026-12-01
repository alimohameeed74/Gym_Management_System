using Gym_Management_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management_System.Controllers
{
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
    }
}
