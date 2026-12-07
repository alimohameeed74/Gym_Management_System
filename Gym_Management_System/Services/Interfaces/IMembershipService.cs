using Gym_Management_System.Entities.Classes;
using Gym_Management_System.ViewModels.Memberships;

namespace Gym_Management_System.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);

        Task<bool> DeleteAsync(int memberId,int planId, CancellationToken ct = default);


    }
}
