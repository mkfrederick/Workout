using System.ComponentModel.DataAnnotations;

namespace Workout.Model
{
    public class User
    {
        public int Id { get; set; }

        [StringLength(50, MinimumLength = 2)]
        [Required]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(150)]
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public ICollection<WorkoutLog> WorkoutLog { get; set; } = new List<WorkoutLog>();
    }
}
