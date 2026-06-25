using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using FitnessTracker.API.DTOs.Workouts;
using FitnessTracker.Core.Entities;
using FitnessTracker.Infrastructure.Data;

namespace FitnessTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WorkoutsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WorkoutsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        }

        [HttpGet]
        public async Task<IActionResult> GetWorkouts()
        {
            var userId = GetUserId();
            var workouts = await _context.Workouts
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.WorkoutDate)
                .ToListAsync();

            return Ok(workouts.Select(w => new WorkoutDto
            {
                Id = w.Id,
                Name = w.Name,
                Sets = w.Sets,
                Reps = w.Reps,
                Weight = w.Weight,
                WorkoutDate = w.WorkoutDate,
                Notes = w.Notes
            }));
        }

        [HttpGet("today")]
        public async Task<IActionResult> GetTodayWorkouts()
        {
            var userId = GetUserId();
            var today = DateTime.UtcNow.Date;
            
            var workouts = await _context.Workouts
                .Where(w => w.UserId == userId && w.WorkoutDate.Date == today)
                .OrderByDescending(w => w.WorkoutDate)
                .ToListAsync();

            return Ok(workouts.Select(w => new WorkoutDto
            {
                Id = w.Id,
                Name = w.Name,
                Sets = w.Sets,
                Reps = w.Reps,
                Weight = w.Weight,
                WorkoutDate = w.WorkoutDate,
                Notes = w.Notes
            }));
        }

        [HttpGet("week")]
        public async Task<IActionResult> GetWeekWorkouts()
        {
            var userId = GetUserId();
            var weekAgo = DateTime.UtcNow.Date.AddDays(-7);
            
            var workouts = await _context.Workouts
                .Where(w => w.UserId == userId && w.WorkoutDate.Date >= weekAgo)
                .OrderByDescending(w => w.WorkoutDate)
                .ToListAsync();

            return Ok(workouts.Select(w => new WorkoutDto
            {
                Id = w.Id,
                Name = w.Name,
                Sets = w.Sets,
                Reps = w.Reps,
                Weight = w.Weight,
                WorkoutDate = w.WorkoutDate,
                Notes = w.Notes
            }));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorkout(int id)
        {
            var userId = GetUserId();
            var workout = await _context.Workouts
                .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

            if (workout == null)
                return NotFound();

            return Ok(new WorkoutDto
            {
                Id = workout.Id,
                Name = workout.Name,
                Sets = workout.Sets,
                Reps = workout.Reps,
                Weight = workout.Weight,
                WorkoutDate = workout.WorkoutDate,
                Notes = workout.Notes
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateWorkout(CreateWorkoutDto dto)
        {
            var userId = GetUserId();

            var workout = new Workout
            {
                UserId = userId,
                Name = dto.Name,
                Sets = dto.Sets,
                Reps = dto.Reps,
                Weight = dto.Weight,
                WorkoutDate = dto.WorkoutDate,
                Notes = dto.Notes
            };

            _context.Workouts.Add(workout);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWorkout), new { id = workout.Id }, new WorkoutDto
            {
                Id = workout.Id,
                Name = workout.Name,
                Sets = workout.Sets,
                Reps = workout.Reps,
                Weight = workout.Weight,
                WorkoutDate = workout.WorkoutDate,
                Notes = workout.Notes
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkout(int id)
        {
            var userId = GetUserId();
            var workout = await _context.Workouts
                .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

            if (workout == null)
                return NotFound();

            _context.Workouts.Remove(workout);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}