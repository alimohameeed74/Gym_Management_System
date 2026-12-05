using AutoMapper;
using Gym_Management_System.Entities.BaseEntities;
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
            CreateTrainerViewModelToTrainer();
            TrainerToUpdateTrainerViewModel();
            UpdateTrainerViewModelToTrainer();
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
        private void CreateTrainerViewModelToTrainer()
        {
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));
        }

        private void TrainerToUpdateTrainerViewModel()
        {
            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));
        }
        private void UpdateTrainerViewModelToTrainer()
        {
            CreateMap<UpdateTrainerViewModel, Trainer>()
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
