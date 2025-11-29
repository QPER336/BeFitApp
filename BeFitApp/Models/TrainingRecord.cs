using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeFitApp.Models
{
    public class TrainingRecord
    {
        public int Id { get; set; }
        public float Weight { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        public int ExerciseTypeId { get; set; }
        public ExerciseType? ExerciseType { get; set; }
        public int TrainingSessionId { get; set; }
        public TrainingSession? TrainingSession { get; set; }
        public string? AppUserId { get; set; }
        
        [ForeignKey("AppUserId")]
        public AppUser? AppUser { get; set; }
    }
}