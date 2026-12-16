using Gym_Management_System.Entities.Classes;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        Task<bool> AnyAsync(Expression<Func<Session, bool>> expression, CancellationToken ct = default);
        Task<IEnumerable<Session>> GetAllSessions(CancellationToken ct = default);
        Task<Session?> GetSessionById(int id, CancellationToken ct = default);
        Task<int> Delete(Session session, CancellationToken ct = default);
        Task<int> Add(Session session, CancellationToken ct = default);
        Task<int> Update(CancellationToken ct = default);
        Task<int> Edit(CancellationToken ct = default);

        Task<int> CountAsync(Expression<Func<Session, bool>>? expression = null, CancellationToken ct = default);

    }
}
