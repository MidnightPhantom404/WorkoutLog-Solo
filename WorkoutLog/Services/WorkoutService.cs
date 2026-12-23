using System;
using System.Collections.Generic;
using System.Linq;

namespace WorkoutLog.Services
{
    public class WorkoutService
    {
        private readonly AppData _data;

        public WorkoutService(AppData data)
        {
            _data = data;
        }

        public void AddWorkout(DateTime date, string name, int duration)
        {
            if (string.IsNullOrWhiteSpace(name) || duration <= 0)
                throw new ArgumentException("Название не может быть пустым, длительность должна быть > 0.");

            int newId = _data.Workouts.Any() ? _data.Workouts.Max(w => w.Id) + 1 : 1;
            _data.Workouts.Add(new Workout
            {
                Id = newId,
                Date = date.Date,
                Name = name.Trim(),
                DurationMinutes = duration
            });
        }

        public List<Workout> GetAllWorkouts() => _data.Workouts;

        public List<Workout> FindByDate(DateTime date)
        {
            return _data.Workouts.Where(w => w.Date == date.Date).ToList();
        }

        public bool DeleteWorkout(int id)
        {
            var w = _data.Workouts.FirstOrDefault(x => x.Id == id);
            if (w == null) return false;
            return _data.Workouts.Remove(w);
        }
    }
}