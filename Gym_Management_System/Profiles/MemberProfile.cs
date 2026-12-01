using AutoMapper;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.ViewModels.Members;

namespace Gym_Management_System.Profiles
{
    public class MemberProfile:Profile
    {

        public MemberProfile()
        {
            MemberToMemberView();
        }

        private void MemberToMemberView()
        {
            CreateMap<Member, MemberViewModel>().ForMember(dest => dest.Gender,
                opt => opt.MapFrom(src => src.Gender.ToString()));
        }
    }
}
