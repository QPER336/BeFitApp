using System.ComponentModel.DataAnnotations;

namespace BeFitApp.Models
{
    public class ExerciseStatsViewModel
    {
        [Display(Name = "Nazwa Ćwiczenia")]
        public string ExerciseName { get; set; } = string.Empty;

        [Display(Name = "Liczba Wykonań (4 tyg.)")]
        public int ExecutionCount { get; set; }

        [Display(Name = "Całkowita Liczba Powtórzeń")]
        public long TotalReps { get; set; }

        [Display(Name = "Średnie Obciążenie (kg)")]
        public decimal AverageWeight { get; set; }

        [Display(Name = "Maksymalne Obciążenie (kg)")]
        public decimal MaxWeight { get; set; }
    }
}