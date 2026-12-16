using Gym_Management_System.ViewModels.Home;

namespace Gym_Management_System.Services.Interfaces
{
    public interface IAnalyticsService
    {

        Task<AnalyticsViewModel> GetData(CancellationToken ct = default);
    }
}
