using Gym_Management_System.Entities.Classes;

namespace Gym_Management_System.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembers(CancellationToken ct = default);
        Task<Member?> GetMemberById(int id, CancellationToken ct = default);
    }
}
