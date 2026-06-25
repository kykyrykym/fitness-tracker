using System;

namespace FitnessTracker.API.DTOs.Nutrition
{
    public class MealDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string MealType { get; set; }
        public int Calories { get; set; }
        public decimal Proteins { get; set; }
        public decimal Carbs { get; set; }
        public decimal Fats { get; set; }
        public DateTime MealDate { get; set; }
    }

    public class CreateMealDto
    {
        public string Name { get; set; }
        public string MealType { get; set; }
        public int Calories { get; set; }
        public decimal Proteins { get; set; }
        public decimal Carbs { get; set; }
        public decimal Fats { get; set; }
        public DateTime MealDate { get; set; }
    }
}
