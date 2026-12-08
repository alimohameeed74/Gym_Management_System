namespace Gym_Management_System.ViewModels.Sessions
{
    public class SessionDetailsViewModel:SessionViewModel
    {
        public TimeSpan Duration { get; set; }

        public string TimeRangeDisplay { get; set; } = null!;

    }
}
