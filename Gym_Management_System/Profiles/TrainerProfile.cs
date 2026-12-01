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
            CreateMap<Trainer, TrainerViewModel>().ForMember(dest => dest.Gender,
                opt => opt.MapFrom(src => src.Gender.ToString()));
            CreateMap<Trainer, TrainerViewModel>().ForMember(dest => dest.Specialization,
                opt => opt.MapFrom(src => src.Specialization.ToString()));
        }
    }
}
