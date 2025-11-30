using System.ComponentModel.DataAnnotations;


namespace BeFit.Models
{
    public class SessionExercise
    {
        public int Id { get; set; }

        [Display(Name = "Typ ćwiczenia")]
        [Required]                      
        public int ExerciseTypeId { get; set; }
        public ExerciseType? ExerciseType { get; set; }

        [Display(Name = "Jednostka treningowa")]
        [Required]                      
        public int TrainingSessionId { get; set; }
        public TrainingSession? TrainingSession { get; set; }

        [Display(Name = "Obciążenie [kg]")]
        public decimal Weight { get; set; }

        [Display(Name = "Liczba serii")]
        public int Sets { get; set; }

        [Display(Name = "Powtórzenia")]
        public int Reps { get; set; }

        [Required]
        public string UserId { get; set; } = default!;
        public AppUser? User { get; set; }
    }
}
