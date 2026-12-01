using AutoMapper;
using Gym_Management_System.Entities.Classes;
using Gym_Management_System.ViewModels.Members;
using Gym_Management_System.ViewModels.Plans;

namespace Gym_Management_System.Profiles
{
    public class PlanProfile:Profile
    {

        public PlanProfile()
        {
            PlanToPlanView();
            PlanToEditPlanView();
        }
        private void PlanToPlanView()
        {
            CreateMap<Plan, PlanViewModel>();
        }
        private void PlanToEditPlanView()
        {
            CreateMap<Plan, EditViewModel>();
        }
    }
}
