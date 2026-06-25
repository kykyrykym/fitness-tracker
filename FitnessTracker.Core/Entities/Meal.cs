using System;

namespace FitnessTracker.Core.Entities
{
    public class Meal : BaseEntity
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string MealType { get; set; }
        public int Calories { get; set; }
        public decimal Proteins { get; set; }
        public decimal Carbs { get; set; }
        public decimal Fats { get; set; }
        public DateTime MealDate { get; set; }
        
        public User User { get; set; }
    }
}