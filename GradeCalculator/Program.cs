using System;
using System.Collections.Generic;
using System.Linq;

namespace GradeCalculator
{
    class Program
    {
        static List<Module> modules = new List<Module>();

        static void Main(string[] args)
        {
            Console.WriteLine("=== Grade Calculator ===\n");

            // Hard‑code six modules, each 20 credits (marks set to 0 initially)
            // Using the constructor instead of object initializer
            modules.Add(new Module("CET254", "Advanced Programming", 20, 0));
            modules.Add(new Module("CET101", "Mathematics for Computing", 20, 0));
            modules.Add(new Module("CET202", "Database Systems", 20, 0));
            modules.Add(new Module("CET310", "Web Development", 20, 0));
            modules.Add(new Module("CET150", "Computer Architecture", 20, 0));
            modules.Add(new Module("CET275", "Software Engineering", 20, 0));

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n--- Menu ---");
                Console.WriteLine("1. Enter / update marks");
                Console.WriteLine("2. Add a new module");
                Console.WriteLine("3. Calculate and show results");
                Console.WriteLine("4. Exit");
                Console.Write("Choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": InputMarks(); break;
                    case "2": AddNewModule(); break;
                    case "3": DisplayResults(); break;
                    case "4": running = false; break;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        static void InputMarks()
        {
            Console.WriteLine("\n--- Enter Marks (0-100) ---");
            foreach (var m in modules)
            {
                int mark;
                do
                {
                    Console.Write($"{m.Id} - {m.Title} (Credits: {m.Credits}): ");
                } while (!int.TryParse(Console.ReadLine(), out mark) || mark < 0 || mark > 100);
                m.Mark = mark;
            }
            Console.WriteLine("Marks saved.");
        }

        static void AddNewModule()
        {
            Console.WriteLine("\n--- New Module ---");
            Console.Write("ID: "); string id = Console.ReadLine();
            Console.Write("Title: "); string title = Console.ReadLine();
            int credits;
            do { Console.Write("Credits: "); } while (!int.TryParse(Console.ReadLine(), out credits) || credits <= 0);
            int mark;
            do { Console.Write("Mark (0-100): "); } while (!int.TryParse(Console.ReadLine(), out mark) || mark < 0 || mark > 100);
            modules.Add(new Module(id, title, credits, mark));
            Console.WriteLine("Module added.");
        }

        // Credit‑weighted average
        static double WeightedAverage(List<Module> list)
        {
            if (list.Count == 0) return 0;
            int totalCredits = list.Sum(m => m.Credits);
            if (totalCredits == 0) return 0;
            return list.Sum(m => m.Mark * m.Credits) / (double)totalCredits;
        }

        // Best average: remove the module with the lowest mark
        static double BestAverage(List<Module> list)
        {
            if (list.Count <= 1) return 0;
            var copy = new List<Module>(list);
            int minMark = copy.Min(m => m.Mark);
            copy.Remove(copy.First(m => m.Mark == minMark));
            return WeightedAverage(copy);
        }

        static void DisplayResults()
        {
            Console.WriteLine("\n=== Module Results ===");
            foreach (var m in modules)
                Console.WriteLine(m.ToString());  // using overridden ToString

            double avg = WeightedAverage(modules);
            double bestAvg = BestAverage(modules);
            Console.WriteLine($"\nCredit‑weighted average: {avg:F2}");
            Console.WriteLine($"Best average (worst grade removed): {bestAvg:F2}");
        }
    }
}