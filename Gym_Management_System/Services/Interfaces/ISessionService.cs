using Gym_Management_System.Entities.Classes;
using Gym_Management_System.ViewModels.Sessions;

namespace Gym_Management_System.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GellAllSessionsAsync(CancellationToken ct = default);
        Task<SessionDetailsViewModel?> GellSessionByIdAsync(int id,CancellationToken ct = default);
        Task<Session?> GellSessionDetailsByIdAsync(int id,CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<bool> AddAsync(Session model, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectListViewModel>> GetTrainerListAsync(CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionByIdToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> EditAsync(Session updatedSession, CancellationToken ct = default);
    }
}
