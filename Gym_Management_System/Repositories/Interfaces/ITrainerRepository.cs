using Gym_Management_System.Entities.Classes;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllTrainers(CancellationToken ct = default);
        Task<Trainer?> GetTrainerById(int id, CancellationToken ct = default);

        Task<int> Update(CancellationToken ct = default);
        Task<int> Add(Trainer trainer, CancellationToken ct = default);
        Task<int> Delete(Trainer trainer, CancellationToken ct = default);
        Task<int> Edit(Trainer updatedTrainer, CancellationToken ct = default);
        Task<int> CountAsync(Expression<Func<Trainer, bool>>? expression = null, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default);
    }
}
