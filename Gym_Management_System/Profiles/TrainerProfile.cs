using AutoMapper;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.ViewModels.Members;
using Gym_Management_System.ViewModels.Trainers;

namespace Gym_Management_System.Profiles
{
    public class TrainerProfile:Profile
    {

        public TrainerProfile()
        {
            TrainerToTrainerView();
        }

        private void TrainerToTrainerView()
        {

            CreateMap<Trainer, TrainerViewModel>().ForMember(dest => dest.Specialization,
                opt => opt.MapFrom(src => src.Specialization.ToString()))
            .ForMember(dest => dest.Address,
            opt => opt.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.Street}-{src.Address.City}"))
                .ForMember(dest => dest.DateOfBirth,
            opt => opt.MapFrom(src => src.DateOfBirth.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.Gender,
            opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.HireDate,
            opt => opt.MapFrom(src => src.HireDate.ToString("yyyy-MM-dd")));


        }
    }
}
