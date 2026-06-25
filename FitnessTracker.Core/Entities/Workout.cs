using System;

namespace FitnessTracker.Core.Entities
{
    public class Workout : BaseEntity
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        public decimal Weight { get; set; }
        public DateTime WorkoutDate { get; set; }
        public string Notes { get; set; }
        
        public User User { get; set; }
    }
}