using System;
using System.Globalization;
using WorkoutLog.Services;

namespace WorkoutLog
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var data = new AppData();
            var workoutService = new WorkoutService(data);

            while (true)
            {
                Console.WriteLine("\n=== WorkoutLog ===");
                Console.WriteLine("1. Добавить тренировку");
                Console.WriteLine("2. Показать все тренировки");
                Console.WriteLine("3. Найти по дате");
                Console.WriteLine("4. Удалить тренировку");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var date = ReadDate("Дата (yyyy-MM-dd): ");
                        Console.Write("Название: ");
                        string name = Console.ReadLine() ?? "";
                        int dur = ReadPositiveInt("Длительность (мин): ");
                        try
                        {
                            workoutService.AddWorkout(date, name, dur);
                            Console.WriteLine("Тренировка добавлена.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Ошибка: {ex.Message}");
                        }
                        break;
                    case "2":
                        PrintWorkouts(workoutService.GetAllWorkouts());
                        break;
                    case "3":
                        var fd = ReadDate("Дата поиска (yyyy-MM-dd): ");
                        PrintWorkouts(workoutService.FindByDate(fd));
                        break;
                    case "4":
                        int id = ReadInt("ID тренировки: ");
                        Console.WriteLine(workoutService.DeleteWorkout(id) ? "Удалено." : "Не найдено.");
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный пункт.");
                        break;
                }
            }
        }

        static void PrintWorkouts(System.Collections.Generic.List<Workout> list)
        {
            if (list.Count == 0) { Console.WriteLine("Записей нет."); return; }
            foreach (var w in list)
                Console.WriteLine($"[{w.Id}] {w.Date:yyyy-MM-dd} | {w.Name} | {w.DurationMinutes} мин");
        }

        static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            while (!int.TryParse(Console.ReadLine(), out int v))
                Console.Write("Ошибка. Введите целое число: ");
            return v;
        }

        static int ReadPositiveInt(string prompt)
        {
            int v;
            do { v = ReadInt(prompt); } while (v <= 0);
            return v;
        }

        static DateTime ReadDate(string prompt)
        {
            Console.Write(prompt);
            while (!DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d))
                Console.Write("Ошибка формата. Введите ГГГГ-ММ-ДД: ");
            return d.Date;
        }
    }
}