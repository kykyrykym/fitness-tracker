using System;

namespace FitnessTracker.API.DTOs.Workouts
{
    public class WorkoutDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        public decimal Weight { get; set; }
        public DateTime WorkoutDate { get; set; }
        public string Notes { get; set; }
    }

    public class CreateWorkoutDto
    {
        public string Name { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        public decimal Weight { get; set; }
        public DateTime WorkoutDate { get; set; }
        public string Notes { get; set; }
    }
}
