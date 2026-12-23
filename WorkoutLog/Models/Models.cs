using System;
using System.Collections.Generic;

namespace WorkoutLog
{
    public class Exercise
    {
        public string Name { get; set; } = string.Empty;
        public int Sets { get; set; }
        public int Reps { get; set; }
    }

    public class Workout
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public List<Exercise> Exercises { get; set; } = new();
    }

    public class WorkoutTemplate
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Exercise> Exercises { get; set; } = new();
    }

    public class AppData
    {
        public List<Workout> Workouts { get; set; } = new();
        public List<WorkoutTemplate> Templates { get; set; } = new();
        public int WeeklyGoal { get; set; } = 3;
    }
}