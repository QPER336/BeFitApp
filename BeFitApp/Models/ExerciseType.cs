using System.ComponentModel.DataAnnotations;

namespace BeFitApp.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa ćwiczenia jest wymagana.")]
        [StringLength(100)]
        [Display(Name = "Nazwa Ćwiczenia")]
        public string Name { get; set; } = string.Empty;
    }
}