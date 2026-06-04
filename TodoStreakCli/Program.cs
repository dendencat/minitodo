using TodoStreak.Core;

namespace TodoStreakCli;

internal static class Program
{
    private static void Main()
    {
        var app = new TodoAppService();
        PrintMessages(app.ProcessStartup());

        Console.WriteLine("=== ToDo Streak CLI ===");
        Console.WriteLine("Commands: list, add <task>, complete <number>, quit");

        var running = true;
        while (running)
        {
            Console.Write("> ");
            var line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split(' ', 2);
            var command = parts[0].ToLowerInvariant();
            var arg = parts.Length > 1 ? parts[1] : string.Empty;

            switch (command)
            {
                case "quit":
                case "exit":
                    running = false;
                    break;

                case "list":
                case "ls":
                    ShowStatus(app.Data);
                    break;

                case "add":
                    PrintMessages(app.AddTask(arg));
                    break;

                case "complete":
                    if (int.TryParse(arg, out var index))
                    {
                        PrintMessages(app.CompleteTask(index - 1));
                    }
                    else
                    {
                        Console.WriteLine("Error: invalid task number. Use list to confirm the number.");
                    }
                    break;

                default:
                    Console.WriteLine("Unknown command.");
                    break;
            }
        }
    }

    private static void ShowStatus(TodoData data)
    {
        Console.WriteLine($"\n[Status] Streak: {data.CurrentStreak} days | Freeze: {data.FreezeCount}");
        Console.WriteLine("--------------------------------");
        if (data.Tasks.Count == 0)
        {
            Console.WriteLine("(No tasks)");
        }
        else
        {
            for (var i = 0; i < data.Tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {data.Tasks[i]}");
            }
        }

        Console.WriteLine("--------------------------------");
    }

    private static void PrintMessages(TodoOperationResult result)
    {
        foreach (var message in result.Messages)
        {
            Console.WriteLine(result.Success ? message : $"Error: {message}");
        }
    }
}
