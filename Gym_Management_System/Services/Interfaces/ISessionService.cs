using Gym_Management_System.ViewModels.Sessions;

namespace Gym_Management_System.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GellAllSessionsAsync(CancellationToken ct = default);
        Task<SessionDetailsViewModel?> GellSessionByIdAsync(int id,CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
