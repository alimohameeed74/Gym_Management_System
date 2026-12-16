using Gym_Management_System.Entities.Classes;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default);

        Task<IEnumerable<Membership>> GetAllMemberships(CancellationToken ct = default);
        Task<Membership?> GetMembershipById(int memberId, int planId, CancellationToken ct = default);
        Task<int> Add(Membership membership, CancellationToken ct = default);
        Task<int> Update(CancellationToken ct = default);
        Task<int> Delete(Membership membership, CancellationToken ct = default);
        Task<int> CountAsync(Expression<Func<Membership, bool>>? expression = null, CancellationToken ct = default);

    }
}
