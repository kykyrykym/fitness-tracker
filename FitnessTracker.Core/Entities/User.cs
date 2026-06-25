using System;
using System.Collections.Generic;

namespace FitnessTracker.Core.Entities
{
    public class User : BaseEntity
    {
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? BirthDate { get; set; }
        public decimal Weight { get; set; } = 75;
        public decimal Height { get; set; } = 180;
        public string Goal { get; set; } = "Набор массы";
        
        // Связи с другими таблицами
        public ICollection<Workout> Workouts { get; set; }
        public ICollection<Meal> Meals { get; set; }
        public ICollection<DailyStat> DailyStats { get; set; }
    }
}