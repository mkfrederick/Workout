using System.ComponentModel.DataAnnotations;

namespace Workout.Model
{
    public enum Type { Cardio, Strength, Flexibility, Balance }
    public class Exercise
    {
        public int Id { get; set; }

        [StringLength(50, MinimumLength = 2)]
        [Required]
        public string Name { get; set; } = string.Empty;

        [EnumDataType(typeof(Type))]
        public Type? Type { get; set; }

        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Muscle Group")]
        public string? MuscleGroup { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Equipment { get; set; } = string.Empty;

        public int? Reps { get; set; } = 0;

        public int? Sets { get; set; } = 0;

        [Display(Name = "Weight (lbs)")]
        public int? Weight { get; set; } = 0;

        public int? Duration { get; set; } = 0;

        public ICollection<WorkoutLog> WorkoutLog { get; set; } = new List<WorkoutLog>();

    }
}