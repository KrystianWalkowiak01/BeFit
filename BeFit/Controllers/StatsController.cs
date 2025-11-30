using System;
using System.Linq;
using System.Threading.Tasks;
using BeFit.Data;
using BeFit.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


namespace BeFit.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var fourWeeksAgo = DateTime.Now.AddDays(-28);

            var query = _context.SessionExercise
                .Include(se => se.ExerciseType)
                .Include(se => se.TrainingSession)
                .Where(se => se.UserId == userId) 
                .Where(se => se.TrainingSession.StartTime >= fourWeeksAgo);

            var list = await query.ToListAsync();

            var stats = list
                .GroupBy(se => se.ExerciseType.Name)
                .Select(g => new ExerciseStatsViewModel
                {
                    ExerciseTypeName = g.Key,
                    SessionsCount = g.Select(se => se.TrainingSessionId).Distinct().Count(),
                    TotalReps = g.Sum(se => se.Sets * se.Reps),
                    AverageWeight = g.Average(se => se.Weight),
                    MaxWeight = g.Max(se => se.Weight)
                })
                .ToList();

            return View(stats);
        }
    }
}
