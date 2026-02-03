using System;
using TvSchedulerApp.Data;
using TvSchedulerApp.IO;
using TvSchedulerApp.Models;
using TvSchedulerApp.Services;

namespace TvSchedulerApp
{
    class Program
    {
        static void Main()
        {
            var scheduler = new SchedulerService();
            var csvLoader = new CsvLoader();
            var csvWriter = new CsvWriter();
            var sqlRepo = new SqlRepository();

            while (true)
            {
                Console.WriteLine("\n=== TV Programme Scheduling System ===");
                Console.WriteLine("1) Load from CSV");
                Console.WriteLine("2) Save to CSV");
                Console.WriteLine("3) Load from SQL");
                Console.WriteLine("4) Save to SQL");
                Console.WriteLine("5) Add programme");
                Console.WriteLine("6) Remove programme by ID");
                Console.WriteLine("7) Search title contains");
                Console.WriteLine("8) View channel schedule (by date)");
                Console.WriteLine("0) Exit");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                try
                {
                    if (choice == "0") return;

                    if (choice == "1")
                    {
                        Console.Write("Enter CSV filename: ");
                        string file = Console.ReadLine();

                        var items = csvLoader.Load(file);
                        scheduler.LoadPrograms(items);

                        Console.WriteLine($"Loaded {items.Count} programmes.");
                    }
                    else if (choice == "2")
                    {
                        Console.Write("Enter output CSV filename: ");
                        string file = Console.ReadLine();

                        csvWriter.Save(file, scheduler.ExportAll());

                        Console.WriteLine("Saved.");
                    }
                    else if (choice == "3")
                    {
                        var items = sqlRepo.LoadAll();
                        scheduler.LoadPrograms(items);

                        Console.WriteLine($"Loaded {items.Count} programmes from SQL.");
                    }
                    else if (choice == "4")
                    {
                        sqlRepo.ReplaceAll(scheduler.ExportAll());
                        Console.WriteLine("Saved to SQL.");
                    }
                    else if (choice == "5")
                    {
                        int id = scheduler.NextId();
                        Console.WriteLine($"New ProgramId: {id}");

                        Console.Write("Title: ");
                        string title = Console.ReadLine();

                        Console.Write("Channel: ");
                        string channel = Console.ReadLine();

                        Console.Write("Start (yyyy-MM-dd HH:mm): ");
                        DateTime start = DateTime.Parse(Console.ReadLine());

                        Console.Write("End (yyyy-MM-dd HH:mm): ");
                        DateTime end = DateTime.Parse(Console.ReadLine());

                        Console.Write("Genre: ");
                        string genre = Console.ReadLine();

                        Console.Write("Description: ");
                        string desc = Console.ReadLine();

                        scheduler.AddProgram(new TvProgram(id, title, channel, start, end, genre, desc), allowReplace: false);
                        Console.WriteLine("Added.");
                    }
                    else if (choice == "6")
                    {
                        Console.Write("ProgramId to remove: ");
                        int id = int.Parse(Console.ReadLine());

                        Console.WriteLine(scheduler.RemoveProgram(id) ? "Removed." : "Not found.");
                    }
                    else if (choice == "7")
                    {
                        Console.Write("Search text: ");
                        string t = Console.ReadLine();

                        var res = scheduler.SearchTitleContains(t);
                        Console.WriteLine($"Found: {res.Count}");

                        for (int i = 0; i < res.Count; i++)
                            Console.WriteLine(res[i]);
                    }
                    else if (choice == "8")
                    {
                        Console.Write("Channel: ");
                        string ch = Console.ReadLine();

                        Console.Write("Date (yyyy-MM-dd): ");
                        DateTime day = DateTime.Parse(Console.ReadLine());

                        var res = scheduler.GetSchedule(ch, day);

                        Console.WriteLine($"Schedule: {res.Count}");
                        for (int i = 0; i < res.Count; i++)
                            Console.WriteLine(res[i]);
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR: " + ex.Message);
                }
            }
        }
    }
}
