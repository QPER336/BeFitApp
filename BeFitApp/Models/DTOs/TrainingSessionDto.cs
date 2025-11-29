using System.ComponentModel.DataAnnotations;

namespace BeFitApp.Models.DTOs
{
    public class TrainingSessionDto
    {
        [Required]
        [Display(Name = "Data Rozpoczęcia")]
        public DateTime StartTime { get; set; }

        [Display(Name = "Opis Sesji")]
        public string? Description { get; set; }
    }
}