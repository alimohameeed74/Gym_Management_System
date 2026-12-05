using Gym_Management_System.Entities.Classes;
using Gym_Management_System.ViewModels.Members;
using Gym_Management_System.ViewModels.Trainers;

namespace Gym_Management_System.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<TrainerViewModel?> GetByIdAsync(int id,CancellationToken ct = default);
        Task<UpdateTrainerViewModel?> GetTrainerDetailsToUpdateByIdAsync(int id, CancellationToken ct = default);
        Task<Trainer?> GetTrainerDetailsByIdAsync(int id, CancellationToken ct = default);
        Task<bool> AddAsync(CreateTrainerViewModel trainer, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<bool> EditAsync(Trainer model, CancellationToken ct = default);
    }
}
