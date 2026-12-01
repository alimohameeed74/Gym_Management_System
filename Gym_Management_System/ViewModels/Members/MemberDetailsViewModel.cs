using Gym_Management_System.Entities.BaseEntities;
using Gym_Management_System.Entities.Enums;

namespace Gym_Management_System.ViewModels.Members
{
    public class MemberDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public Gender Gender { get; set; }
        public string? photo { get; set; }
        public Address Address { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }


    }
}
