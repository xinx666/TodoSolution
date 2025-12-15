
using System;
using Todo.Core; 

namespace Todo.App
{
    class Program
    {
        static void Main(string[] args)
        {
            var list = new TodoList();
            string filename = "tasks.json"; // Имя файла для сохранения

            Console.WriteLine("Todo App with Save/Load. Commands: add, list, save, load, exit");

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;

                var parts = input.Split(' ', 2);
                var command = parts[0].ToLower();
                var arg = parts.Length > 1 ? parts[1] : "";

                try
                {
                    switch (command)
                    {
                        case "add":
                            list.Add(arg);
                            Console.WriteLine("Added.");
                            break;

                        case "list":
                            foreach (var item in list.Items)
                            {
                               
                                string status = item.IsDone ? "[V]" : "[ ]";
                                Console.WriteLine($"{status} {item.Id.ToString().Substring(0, 4)}... : {item.Title}");
                            }
                            if (list.Count == 0) Console.WriteLine("List is empty.");
                            break;

                        case "save":
                            list.Save(filename);
                            Console.WriteLine($"Saved to {filename}");
                            break;

                        case "load":
                            list.Load(filename);
                            Console.WriteLine($"Loaded from {filename}. Items count: {list.Count}");
                            break;

                        case "exit":
                            return;

                        default:
                            Console.WriteLine("Unknown command.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}