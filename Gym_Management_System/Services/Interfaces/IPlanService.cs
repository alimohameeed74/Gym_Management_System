using Gym_Management_System.Entities.Classes;
using Gym_Management_System.ViewModels.Plans;

namespace Gym_Management_System.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct = default);

        Task<EditViewModel?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<Plan?> GetPlanDetailsAsync(int id, CancellationToken ct = default);

        Task<bool> UpdateAsync(CancellationToken ct = default);
    }
}
