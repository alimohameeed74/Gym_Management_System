using AutoMapper;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Memberships;

namespace Gym_Management_System.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository membershipRepository, IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<bool> DeleteAsync(int memberId,int planId, CancellationToken ct = default)
        {
            var membership = await _membershipRepository.GetMembershipById(memberId, planId, ct);
            if (membership is null) return false;
            if (!(membership.StartDate <= DateTime.Now && membership.EndDate >= DateTime.Now)) return false;
            return await _membershipRepository.Delete(membership, ct) > 0;

        } 

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMemberships(ct);
            return _mapper.Map<IEnumerable<Membership>, IEnumerable<MembershipViewModel>>(memberships);
        }
    }
}
