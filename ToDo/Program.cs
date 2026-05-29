using System;
using System.Collections.Generic;

namespace ToDoApp
{
    class TodoItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string Priority { get; set; }
        public bool IsCompleted { get; set; }
    }

    class Program
    {
        static List<TodoItem> tasks = new List<TodoItem>();
        static int nextId = 1;

        static void Main()
        {
            while (true)
            {
                ShowMenu();
                string choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": AddTask(); break;
                    case "2": ShowTasks(); break;
                    case "3": MarkCompleted(); break;
                    case "4": DeleteTask(); break;
                    case "5": SearchTask(); break;
                    case "6": FilterByDate(); break;
                    case "7":
                        Console.WriteLine("Dastur yopilmoqda...");
                        return;
                    default:
                        Console.WriteLine("Noto'g'ri tanlov. Qayta urinib ko'ring.");
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("================================");
            Console.WriteLine("   TODO VAZIFALAR");
            Console.WriteLine("================================");
            Console.WriteLine("1. Vazifa qo'shish");
            Console.WriteLine("2. Vazifalarni ko'rish");
            Console.WriteLine("3. Vazifani bajarildi deb belgilash");
            Console.WriteLine("4. Vazifani o'chirish");
            Console.WriteLine("5. Vazifa qidirish (nom bo'yicha)");
            Console.WriteLine("6. Sana bo'yicha filtr");
            Console.WriteLine("7. Chiqish");
            Console.Write("Tanlov: ");
        }

        static void AddTask()
        {
            Console.Write("Vazifa nomi: ");
            string name = Console.ReadLine()?.Trim() ?? "";

            DateTime date;
            Console.Write("Sana (yyyy-MM-dd): ");
            while (!DateTime.TryParse(Console.ReadLine(), out date))
            {
                Console.Write("Noto'g'ri format. Qayta kiriting (yyyy-MM-dd): ");
            }

            Console.Write("Muhimlik darajasi (Yuqori/Orta/Past): ");
            string priority = Console.ReadLine()?.Trim() ?? "Orta";

            tasks.Add(new TodoItem
            {
                Id = nextId++,
                Name = name,
                Date = date.Date,
                Priority = priority,
                IsCompleted = false
            });

            Console.WriteLine("Vazifa qo'shildi.");
        }

        static void ShowTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("Vazifalar yo'q.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("{0,-5} {1,-25} {2,-12} {3,-8} {4}", "ID", "Nomi", "Sana", "Muhimlik", "Holat");
            Console.WriteLine(new string('-', 70));

            foreach (var t in tasks)
            {
                string status = t.IsCompleted ? "Bajarildi" : "Bajarilmagan";
                Console.WriteLine("{0,-5} {1,-25} {2,-12} {3,-8} {4}",
                    t.Id, Truncate(t.Name, 25), t.Date.ToString("yyyy-MM-dd"), t.Priority, status);
            }
        }

        static void MarkCompleted()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("Vazifalar yo'q.");
                return;
            }

            ShowTasks();
            Console.Write("Bajarildi deb belgilash uchun ID kiriting: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var task = tasks.Find(t => t.Id == id);
                if (task != null)
                {
                    task.IsCompleted = true;
                    Console.WriteLine("Vazifa bajarildi deb belgilandi.");
                }
                else Console.WriteLine("Bunday IDli vazifa topilmadi.");
            }
            else Console.WriteLine("Noto'g'ri ID.");
        }

        static void DeleteTask()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("Vazifalar yo'q.");
                return;
            }

            ShowTasks();
            Console.Write("O'chirish uchun ID kiriting: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var task = tasks.Find(t => t.Id == id);
                if (task != null)
                {
                    tasks.Remove(task);
                    Console.WriteLine("Vazifa o'chirildi.");
                }
                else Console.WriteLine("Bunday IDli vazifa topilmadi.");
            }
            else Console.WriteLine("Noto'g'ri ID.");
        }

        static void SearchTask()
        {
            Console.Write("Qidirish (nom bo'yicha): ");
            string keyword = Console.ReadLine()?.Trim().ToLower() ?? "";

            var results = tasks.FindAll(t => t.Name?.ToLower().Contains(keyword) == true);

            if (results.Count == 0)
            {
                Console.WriteLine("Hech narsa topilmadi.");
                return;
            }

            foreach (var t in results)
            {
                string status = t.IsCompleted ? "Bajarildi" : "Bajarilmagan";
                Console.WriteLine("[{0}] {1} | {2} | {3}", t.Id, t.Name, t.Date.ToString("yyyy-MM-dd"), status);
            }
        }

        static void FilterByDate()
        {
            Console.Write("Sana kiriting (yyyy-MM-dd): ");
            if (DateTime.TryParse(Console.ReadLine(), out DateTime date))
            {
                var results = tasks.FindAll(t => t.Date.Date == date.Date);

                if (results.Count == 0)
                {
                    Console.WriteLine("Bu sanada vazifa yo'q.");
                    return;
                }

                foreach (var t in results)
                {
                    string status = t.IsCompleted ? "Bajarildi" : "Bajarilmagan";
                    Console.WriteLine("[{0}] {1} | {2} | {3}", t.Id, t.Name, t.Priority, status);
                }
            }
            else Console.WriteLine("Noto'g'ri sana formati.");
        }

        static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength - 3) + "...";
        }
    }
}