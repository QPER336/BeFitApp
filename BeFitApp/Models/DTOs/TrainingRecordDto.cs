using System.ComponentModel.DataAnnotations;

namespace BeFitApp.Models.DTOs
{
    public class TrainingRecordDto
    {
        [Required]
        public float Weight { get; set; }
        [Required]
        public int Sets { get; set; }
        [Required]
        public int Reps { get; set; }

        [Required]
        public int ExerciseTypeId { get; set; }
        [Required]
        public int TrainingSessionId { get; set; }
    }
}