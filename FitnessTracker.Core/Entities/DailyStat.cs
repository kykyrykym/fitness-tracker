using System;

namespace FitnessTracker.Core.Entities
{
    public class DailyStat : BaseEntity
    {
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public int TotalCalories { get; set; }
        public int WorkoutsCount { get; set; }
        
        public User User { get; set; }
    }
}