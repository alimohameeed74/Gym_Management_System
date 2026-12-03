using Gym_Management_System.ViewModels.Trainers;

namespace Gym_Management_System.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<TrainerViewModel?> GetByIdAsync(int id,CancellationToken ct = default);
    }
}
