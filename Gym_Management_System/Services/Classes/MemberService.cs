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
        private readonly IMembershipRepository _membershipRepository;

        public MemberService(IMemberRepository memberRepository, IMapper mapper,
            IMembershipRepository membershipRepository)
        {
            _memberRepository = memberRepository;
           _mapper = mapper;
            _membershipRepository = membershipRepository;
        }

        public async Task<bool> AddAsync(CreateMemberViewModel member, CancellationToken ct = default)
        {
            var isOldEnough = member.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
            if (!isOldEnough) return false;
            if (await _memberRepository.AnyAsync(m => m.Email == member.Email)
                || await _memberRepository.AnyAsync(m => m.Phone == member.Phone)) return false;
            var member_ = _mapper.Map<CreateMemberViewModel, Member>(member);
            var result = await _memberRepository.Add(member_, ct) > 0;
           return result;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberById(id, ct);
            if (member is null) return false;
            if(await _membershipRepository.AnyAsync(mp => mp.MemberId == id && DateTime.Now < mp.EndDate))
            {
                return false;
            }
            return await _memberRepository.Delete(member, ct) > 0;
        }

        public async Task<bool> EditAsync( Member model ,CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != model.Id)
              || await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != model.Id)) return false;
            return await _memberRepository.Edit(model,ct) > 0;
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
        
        public async Task<Member?> GetMemberDetailsByIdAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberById(id, ct);
            if (member is null) return null;
            return member;
        }

        public async Task<UpdateMemberViewModel?> GetMemberDetailsToUpdateByIdAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberById(id, ct);
            if (member is null) return null;
            var memberViewModel = _mapper.Map<Member, UpdateMemberViewModel>(member);
      
            return memberViewModel;
        }


    }
}
