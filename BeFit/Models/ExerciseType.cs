using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }


        [Required]
        [MaxLength(100)]
        [Display(Name = "Nazwa ćwiczenia")]
        public string Name { get; set; } = default;

        [Display(Name = "Wykonania tego ćwiczenia")]
        public ICollection<SessionExercise> SessionExercises { get; set; } = new List<SessionExercise>();

    } 
}
