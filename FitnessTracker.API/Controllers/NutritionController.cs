using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using FitnessTracker.API.DTOs.Nutrition;
using FitnessTracker.Core.Entities;
using FitnessTracker.Infrastructure.Data;

namespace FitnessTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NutritionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public NutritionController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

        [HttpGet]
        public async Task<IActionResult> GetMeals()
        {
            var userId = GetUserId();
            var meals = await _context.Meals.Where(m => m.UserId == userId).OrderByDescending(m => m.MealDate).ToListAsync();
            return Ok(meals);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMeal(CreateMealDto dto)
        {
            var userId = GetUserId();
            var meal = new Meal
            {
                UserId = userId,
                Name = dto.Name,
                MealType = dto.MealType,
                Calories = dto.Calories,
                Proteins = dto.Proteins,
                Carbs = dto.Carbs,
                Fats = dto.Fats,
                MealDate = dto.MealDate
            };
            _context.Meals.Add(meal);
            await _context.SaveChangesAsync();
            return Ok(meal);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMeal(int id)
        {
            var userId = GetUserId();
            var meal = await _context.Meals.FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
            if (meal == null) return NotFound();
            _context.Meals.Remove(meal);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
