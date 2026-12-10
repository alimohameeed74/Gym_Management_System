using AutoMapper;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.ViewModels.Sessions;

namespace Gym_Management_System.Profiles
{
    public class SessionProfile : Profile
    {
        public SessionProfile()
        {
            SessionToSessionViewModel();
            SessionToSessionDetailsViewModel();
            TrainerToTrainerSelectListViewModel();
            CreateSessionToSessionViewModel();
            UpdateSessionViewModelToSession();
            SessionToUpdateSessionViewModel();
        }

        private void SessionToSessionViewModel()
        {
            CreateMap<Session, SessionViewModel>()
             .ForMember(dest => dest.TrainerName,
                opt => opt.MapFrom(src => src.Trainer.Name))
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src =>
                src.StartDate > DateTime.Now ? "Upcoming" :
                src.EndDate < DateTime.Now ? "Completed" :
            "Active"
        ));
        }

        private void SessionToSessionDetailsViewModel()
        {
            CreateMap<Session, SessionDetailsViewModel>()
               .ForMember(dest => dest.Duration,
                   opt => opt.MapFrom(src => src.EndDate - src.StartDate))
               .ForMember(dest => dest.TimeRangeDisplay,
                   opt => opt.MapFrom(src =>
                       $"{src.StartDate:hh:mm tt} - {src.EndDate:hh:mm tt}"))

                .ForMember(dest => dest.TrainerName,
                opt => opt.MapFrom(src => src.Trainer.Name))
                  .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src =>
                        src.StartDate > DateTime.Now ? "Upcoming" :
                        src.EndDate < DateTime.Now ? "Completed" :
                        "Ongoing"
                ));
        }

        private void TrainerToTrainerSelectListViewModel()
        {
            CreateMap<Trainer, TrainerSelectListViewModel>();
        }

        private void CreateSessionToSessionViewModel()
        {
            CreateMap<Session, CreateSessionViewModel>();

        }
        private void UpdateSessionViewModelToSession()
        {
            CreateMap<UpdateSessionViewModel, Session>();

        }
        private void SessionToUpdateSessionViewModel()
        {
            CreateMap<Session, UpdateSessionViewModel>();

        }
    }
}  
