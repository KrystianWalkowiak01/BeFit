using System.ComponentModel.DataAnnotations;

namespace BeFit.ViewModels
{
    public class ExerciseStatsViewModel
    {
        [Display(Name = "Typ ćwiczenia")]
        public string ExerciseTypeName { get; set; } = string.Empty;

        [Display(Name = "Liczba sesji treningowych")]
        public int SessionsCount { get; set; }

        [Display(Name = "Łączna liczba powtórzeń")]
        public int TotalReps { get; set; }

        [Display(Name = "Średnie obciążenie [kg]")]
        public decimal AverageWeight { get; set; }

        [Display(Name = "Maksymalne obciążenie [kg]")]
        public decimal MaxWeight { get; set; }
    }
}
