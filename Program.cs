using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TaskManager
{
    // مدل داده برای هر وظیفه
    public class TodoTask
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Priority { get; set; } // اولویت: High, Medium, Low
        public bool IsCompleted { get; set; }
    }

    class Program
    {
        static List<TodoTask> tasks = new List<TodoTask>();
        static int nextId = 1;
        static string filePath = "tasks.txt";

        static void Main(string[] args)
        {
            LoadTasks(); // بارگذاری داده‌های قبلی

            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("===== SMART TASK MANAGER =====");
                Console.ResetColor();
                Console.WriteLine("1. Add New Task");
                Console.WriteLine("2. View All Tasks");
                Console.WriteLine("3. Mark Task as Completed");
                Console.WriteLine("4. Delete Task");
                Console.WriteLine("5. Exit");
                Console.Write("\nSelect an option: ");

                string choice = Console.ReadLine();

                if (choice == "1") AddTask();
                else if (choice == "2") ShowTasks();
                else if (choice == "3") CompleteTask();
                else if (choice == "4") DeleteTask();
                else if (choice == "5") break;
                else
                {
                    Console.WriteLine("Invalid choice! Press any key...");
                    Console.ReadKey();
                }
            }
        }

        static void AddTask()
        {
            Console.Clear();
            Console.WriteLine("--- Add New Task ---");

            TodoTask newTask = new TodoTask();
            newTask.Id = nextId++;

            Console.Write("Task Title: ");
            newTask.Title = Console.ReadLine();

            Console.Write("Priority (High/Medium/Low): ");
            newTask.Priority = Console.ReadLine();

            newTask.IsCompleted = false;

            tasks.Add(newTask);
            SaveTasks();

            Console.WriteLine("\nTask added! Press any key...");
            Console.ReadKey();
        }

        static void ShowTasks()
        {
            Console.Clear();
            Console.WriteLine("ID | Status      | Priority   | Title");
            Console.WriteLine("--------------------------------------------------");

            if (tasks.Count == 0) Console.WriteLine("No tasks found.");
            else
            {
                foreach (var t in tasks)
                {
                    string status = t.IsCompleted ? "[Done]" : "[Pending]";
                    Console.WriteLine($"{t.Id,-2} | {status,-11} | {t.Priority,-10} | {t.Title}");
                }
            }
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        static void CompleteTask()
        {
            Console.Clear();
            Console.Write("Enter Task ID to mark as completed: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var task = tasks.FirstOrDefault(t => t.Id == id);
                if (task != null)
                {
                    task.IsCompleted = true;
                    SaveTasks();
                    Console.WriteLine("Task updated!");
                }
                else Console.WriteLine("Task not found.");
            }
            Console.ReadKey();
        }

        static void DeleteTask()
        {
            Console.Clear();
            Console.Write("Enter Task ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var task = tasks.FirstOrDefault(t => t.Id == id);
                if (task != null)
                {
                    tasks.Remove(task);
                    SaveTasks();
                    Console.WriteLine("Task deleted!");
                }
                else Console.WriteLine("Task not found.");
            }
            Console.ReadKey();
        }

        static void SaveTasks()
        {
            var lines = tasks.Select(t => $"{t.Id},{t.Title},{t.Priority},{t.IsCompleted}");
            File.WriteAllLines(filePath, lines);
        }

        static void LoadTasks()
        {
            if (File.Exists(filePath))
            {
                var lines = File.ReadAllLines(filePath);
                tasks = lines.Select(line => {
                    var p = line.Split(',');
                    return new TodoTask
                    {
                        Id = int.Parse(p[0]),
                        Title = p[1],
                        Priority = p[2],
                        IsCompleted = bool.Parse(p[3])
                    };
                }).ToList();
                if (tasks.Count > 0) nextId = tasks.Max(x => x.Id) + 1;
            }
        }
    }
}