using Gym_Management_System.Entities.Classes;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GellAll(CancellationToken ct = default);
        Task<Plan?> GetById(int id, CancellationToken ct = default);

        Task<int> Update(CancellationToken ct = default);

        Task<int> CountAsync(Expression<Func<Plan,bool>>? expression = null, CancellationToken ct = default);

    }
}
