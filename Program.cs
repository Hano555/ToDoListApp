using System;
using System.Collections.Generic;
using System.Linq;

public class ToDoListApp
{
    public static void Main()
    {
        
        //1. We will initialise our storage for later - for storage we will use LINQ and Lists
        List<string> tasks = [];

        bool running = true;

        Console.WriteLine("---MY TO-DO LIST ---");

        while (running)
        {
            Console.Write("\nEnter a command (add, list, remove, exit): ");
            string input = Console.ReadLine()?.ToLower().Trim() ?? "";

            //2. Handle the 'exit' command
            if(input == "exit") running = false;

            else if (input == "list")
            {
                if(tasks.Count == 0) Console.WriteLine("Your list is empty");

                else
                {
                    Console.WriteLine("\nYour Current Tasks:");

                    //we will sort the list alphabetically before displaying to the user
                    var sortedTasks = tasks.OrderBy(t => t).ToList();

                    for (int i = 0; i < sortedTasks.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {sortedTasks[i]}");
                    }
                }
                
            }

            else if (input.StartsWith("add "))
            {
                string[] parts = input.Split(' ', 2);

                if(parts.Length > 1)
                {
                    string taskDescription = parts[1];
                    tasks.Add(taskDescription);
                    Console.WriteLine("Task added!");
                }

            }

            else if (input.StartsWith("remove "))
            {
                string[] parts = input.Split(' ');

                if(parts.Length > 1 && int.TryParse(parts[1], out int index))
                {
                    // this is for zero index 
                    int actualindex = index - 1;

                    if(actualindex >= 0 && actualindex < tasks.Count)
                    {
                        tasks.RemoveAt(actualindex);
                        Console.WriteLine("Task removed!");
                    }
                }

                else Console.WriteLine("Invalid task number.");
            }

            else if (input == "clear")
            {
                Console.Write("Are you sure you want to delete ALL tasks? (y/n): ");
                string confirm = Console.ReadLine()?.ToLower() ?? "";

                if(confirm == "y")
                {
                    tasks.Clear();
                    Console.WriteLine("Tasks cleared!");
                }

                else Console.WriteLine("Clear cancelled.");
            }

            else Console.WriteLine("Unrecognised command is being pased. Please try again!");

        }
    }
}