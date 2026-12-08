namespace Gym_Management_System.ViewModels.Sessions
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string TrainerName { get; set; } = null!;
        public string Status { get; set; } = null!;
    }
}
