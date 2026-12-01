using Gym_Management_System.Entities.Classes;

namespace Gym_Management_System.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllTrainers(CancellationToken ct = default);
    }
}
