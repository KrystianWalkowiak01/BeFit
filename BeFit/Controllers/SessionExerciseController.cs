using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using BeFit.Data;
using BeFit.Models;
using System.Security.Claims;
using BeFit.DTOs;


namespace BeFit.Controllers
{
    [Authorize]
    public class SessionExerciseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SessionExerciseController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        // GET: SessionExercises
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();

            var exercises = await _context.SessionExercise
                .Include(se => se.ExerciseType)
                .Include(se => se.TrainingSession)
                .Where(se => se.TrainingSession.UserId == userId)
                .ToListAsync();

            return View(exercises);
        }


        // GET: SessionExercises/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var userId = GetUserId();

            var exercise = await _context.SessionExercise
                .Include(se => se.ExerciseType)
                .Include(se => se.TrainingSession)
                .FirstOrDefaultAsync(se => se.Id == id && se.UserId == userId);

            if (exercise == null)
                return NotFound();

            return View(exercise);
        }


        // GET: SessionExercises/Create
        public IActionResult Create()
        {
            var userId = GetUserId();

            ViewData["ExerciseTypeId"] = new SelectList(
                _context.ExerciseTypes.OrderBy(e => e.Name),
                "Id", "Name");

            ViewData["TrainingSessionId"] = new SelectList(
                _context.TrainingSession
                    .Where(ts => ts.UserId == userId)
                    .OrderByDescending(ts => ts.StartTime),
                "Id", "StartTime");

            return View(new SessionExerciseDTO());
        }


        // POST: SessionExercises/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SessionExerciseDTO dto)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            if (!ModelState.IsValid)
            {
                // ważne: przy błędach odświeżamy listy Z TYM SAMYM filtrem
                ViewData["ExerciseTypeId"] = new SelectList(
                    _context.ExerciseTypes.OrderBy(e => e.Name),
                    "Id", "Name", dto.ExerciseTypeId);

                ViewData["TrainingSessionId"] = new SelectList(
                    _context.TrainingSession
                        .Where(ts => ts.UserId == userId)
                        .OrderByDescending(ts => ts.StartTime),
                    "Id", "StartTime", dto.TrainingSessionId);

                return View(dto);
            }

            var entity = new SessionExercise
            {
                ExerciseTypeId = dto.ExerciseTypeId,
                TrainingSessionId = dto.TrainingSessionId,
                Weight = dto.Weight,
                Sets = dto.Sets,
                Reps = dto.Reps,
                UserId = userId
            };

            _context.SessionExercise.Add(entity);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        // GET: SessionExercises/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var userId = GetUserId();

            var exercise = await _context.SessionExercise
                .FirstOrDefaultAsync(se => se.Id == id && se.UserId == userId);

            if (exercise == null)
                return NotFound();

            var dto = new SessionExerciseDTO
            {
                ExerciseTypeId = exercise.ExerciseTypeId,
                TrainingSessionId = exercise.TrainingSessionId,
                Weight = exercise.Weight,
                Sets = exercise.Sets,
                Reps = exercise.Reps
            };

            ViewData["ExerciseTypeId"] = new SelectList(
                _context.ExerciseTypes.OrderBy(e => e.Name),
                "Id", "Name", dto.ExerciseTypeId);

            ViewData["TrainingSessionId"] = new SelectList(
                _context.TrainingSession
                    .Where(ts => ts.UserId == userId)
                    .OrderByDescending(ts => ts.StartTime),
                "Id", "StartTime", dto.TrainingSessionId);

            return View(dto);
        }


        // POST: SessionExercises/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SessionExerciseDTO dto)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            if (!ModelState.IsValid)
            {
                ViewData["ExerciseTypeId"] = new SelectList(
                    _context.ExerciseTypes.OrderBy(e => e.Name),
                    "Id", "Name", dto.ExerciseTypeId);

                ViewData["TrainingSessionId"] = new SelectList(
                    _context.TrainingSession
                        .Where(ts => ts.UserId == userId)
                        .OrderByDescending(ts => ts.StartTime),
                    "Id", "StartTime", dto.TrainingSessionId);

                return View(dto);
            }

            var exercise = await _context.SessionExercise
                .FirstOrDefaultAsync(se => se.Id == id && se.UserId == userId);

            if (exercise == null)
                return NotFound();

            exercise.ExerciseTypeId = dto.ExerciseTypeId;
            exercise.TrainingSessionId = dto.TrainingSessionId;
            exercise.Weight = dto.Weight;
            exercise.Sets = dto.Sets;
            exercise.Reps = dto.Reps;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        // GET: SessionExercises/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var userId = GetUserId();

            var exercise = await _context.SessionExercise
                .Include(se => se.ExerciseType)
                .Include(se => se.TrainingSession)
                .FirstOrDefaultAsync(se => se.Id == id && se.UserId == userId);

            if (exercise == null)
                return NotFound();

            return View(exercise);
        }


        // POST: SessionExercises/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = GetUserId();

            var exercise = await _context.SessionExercise
                .FirstOrDefaultAsync(se => se.Id == id && se.UserId == userId);

            if (exercise == null)
                return NotFound();

            _context.SessionExercise.Remove(exercise);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SessionExerciseExists(int id)
        {
            return _context.SessionExercise.Any(e => e.Id == id);
        }
    }
}
