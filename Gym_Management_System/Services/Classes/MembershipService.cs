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
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;

        public MembershipService(IMembershipRepository membershipRepository, IMapper mapper,
            IMemberRepository memberRepository, IPlanRepository planRepository)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
        }

        public async Task<bool> AddAsync(Membership model,CancellationToken ct = default)
        {
  
            var member =await  _memberRepository.GetMemberById(model.MemberId,ct);
            if (member is null) return false;
            var plan = await _planRepository.GetById(model.PlanId, ct);

            if (plan is null || !plan.IsActive) return false;
            if (model.StartDate < DateTime.Today) return false;
            return await _membershipRepository.Add(model, ct) > 0;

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

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownList(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembers(ct);
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownList(CancellationToken ct = default)
        {
            var plans = await _planRepository.GellAll(ct);
            return _mapper.Map<IEnumerable<Plan>, IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
