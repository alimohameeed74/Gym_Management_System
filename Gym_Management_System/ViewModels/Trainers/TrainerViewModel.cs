using Gym_Management_System.Entities.BaseEntities;
using Gym_Management_System.Entities.Enums;

namespace Gym_Management_System.ViewModels.Trainers
{
    public class TrainerViewModel

    {

        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string DateOfBirth { get; set; } = null!;
        public string HireDate { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public string Specialization { get; set; } = null!;
    }
}
