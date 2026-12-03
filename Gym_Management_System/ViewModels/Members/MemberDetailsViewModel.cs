using Gym_Management_System.Entities.BaseEntities;
using Gym_Management_System.Entities.Enums;

namespace Gym_Management_System.ViewModels.Members
{
    public class MemberDetailsViewModel: MemberViewModel
    {
        public string Address { get; set; } = null!;
        public string DateOfBirth { get; set; } = null!;

        public string? PlanName { get; set; }
        public string Status { get; set; } = null!;
        public string StartDate { get; set; } = null!;
        public string EndDate { get; set; } = null!;


    }
}
