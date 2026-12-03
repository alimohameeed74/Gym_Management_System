using AutoMapper;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Members;

namespace Gym_Management_System.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
           _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembers(ct);
            // Mapping Members to MembersViewModel
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberById(id, ct);
            if (member is null) return null;
            var memberViewModel = _mapper.Map<Member, MemberDetailsViewModel>(member);
            var membership = member.Memberships.FirstOrDefault();
            if(membership is not null)
            {
                memberViewModel.Status = membership.StartDate <= DateTime.Now ? "Active" : "Upcomming";
            }
            return memberViewModel;

        }
    }
}
