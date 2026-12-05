using Gym_Management_System.Entities.Classes;
using Gym_Management_System.ViewModels.Members;

namespace Gym_Management_System.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemberDetailsToUpdateByIdAsync(int id, CancellationToken ct = default);
        Task<Member?> GetMemberDetailsByIdAsync(int id, CancellationToken ct = default);
        Task<bool> AddAsync(CreateMemberViewModel member, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<bool> EditAsync(Member model, CancellationToken ct = default);
    }
}
