using Gym_Management_System.Entities.Classes;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembers(CancellationToken ct = default);
        Task<Member?> GetMemberById(int id, CancellationToken ct = default);
        Task <int> Update(CancellationToken ct= default);
        Task<int> Add(Member member, CancellationToken ct = default);
        Task<int> Delete(Member member, CancellationToken ct = default);
        Task<int> Edit(Member updatedMember, CancellationToken ct = default);
       
        Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default);

        Task<int> CountAsync(Expression<Func<Member, bool>>? expression = null, CancellationToken ct = default);
    }
}
