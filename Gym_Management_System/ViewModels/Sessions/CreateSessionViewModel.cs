using System.ComponentModel.DataAnnotations;

namespace Gym_Management_System.ViewModels.Sessions
{
    public class CreateSessionViewModel
    {
        [Required]
        [StringLength(500)]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Please choose a trainer")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }


        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25")]
        public int Capacity { get; set; }


        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "End Date")]
        public DateTime? EndDate { get; set; }
    }
}
