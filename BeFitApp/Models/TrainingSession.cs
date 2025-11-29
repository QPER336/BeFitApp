using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 

namespace BeFitApp.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Data Rozpoczęcia")]
        public DateTime StartTime { get; set; }

        [Display(Name = "Opis Sesji")]
        public string? Description { get; set; }

        public ICollection<TrainingRecord>? TrainingRecords { get; set; }
        public string? AppUserId { get; set; }

        [ForeignKey("AppUserId")]
        public AppUser? AppUser { get; set; }
    }
}