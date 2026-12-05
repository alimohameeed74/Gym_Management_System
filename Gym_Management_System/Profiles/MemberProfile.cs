using AutoMapper;
using Gym_Management_System.Entities.BaseEntities;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.ViewModels.Members;

namespace Gym_Management_System.Profiles
{
    public class MemberProfile:Profile
    {

        public MemberProfile()
        {
            MemberToMemberView();
            MemberToMemberDetailsViewModel();
            CreateMemberViewModelToMember();
            MemberToUpdateMemberViewModel();
            UpdateMemberViewModelToMember();
        }

        private void MemberToMemberView()
        {
            // Member to MemberViewModel
            CreateMap<Member, MemberViewModel>().ForMember(dest => dest.Gender,
                opt => opt.MapFrom(src => src.Gender.ToString()));

        }
        private void MemberToMemberDetailsViewModel()
        {
            // Member to MemberDetailsViewModel
            CreateMap<Member, MemberDetailsViewModel>().ForMember(dest => dest.Gender,
                opt => opt.MapFrom(src => src.Gender.ToString()))
              .ForMember(dest => dest.Address,
            opt => opt.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.Street}-{src.Address.City}"))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(
                    src => src.Memberships.Select(m => m.Plan.Name).FirstOrDefault()
                    ))
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.Memberships
                .Any() ? src.Memberships.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.Memberships
                .Any() ? src.Memberships.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.Status, opt => opt.Ignore());

        }

        private void CreateMemberViewModelToMember()
        {
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));
        }

        private void MemberToUpdateMemberViewModel()
        {
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));
        }
        private void UpdateMemberViewModelToMember()
        {
            CreateMap<UpdateMemberViewModel, Member>()
                  .ForMember(dest => dest.Name, opt => opt.Ignore())
                  .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                  {
                      BuildingNumber = src.BuildingNumber,
                      City = src.City,
                      Street = src.Street
                  }));
        }
    }
}
