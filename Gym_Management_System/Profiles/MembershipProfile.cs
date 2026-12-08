using AutoMapper;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.ViewModels.Memberships;

namespace Gym_Management_System.Profiles
{
    public class MembershipProfile:Profile
    {


        public MembershipProfile()
        {
            MembershipToMembershipViewModel();
            MemberToMemberSelectListViewModel();
            PlanToPlanSelectListViewModel();
            CreateMembershipToMembershipViewModel();
        }

        private void MembershipToMembershipViewModel()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src =>
                    src.StartDate > DateTime.Now ? "Upcoming" :
                    src.EndDate < DateTime.Now ? "Expired" :
                    "Active"
                ));

        }

        private void MemberToMemberSelectListViewModel()
        {
            CreateMap<Member, MemberSelectListViewModel>();

        }
        private void PlanToPlanSelectListViewModel()
        {
            CreateMap<Plan, PlanSelectListViewModel>();

        }
        private void CreateMembershipToMembershipViewModel()
        {
            CreateMap<CreateMembershipViewModel,Membership>();
        }
    }
}
