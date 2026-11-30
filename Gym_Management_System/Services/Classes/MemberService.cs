using Gym_Management_System.Entities.Classes;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Members;

namespace Gym_Management_System.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }
        //public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        //{
        //    var members = await _memberRepository.GetAllMembers(ct);
        //    // Mapping Members to MembersViewModel
        //}
        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _memberRepository.GetAllMembers(ct);
            // Mapping Members to MembersViewModel
        }
    }
}
