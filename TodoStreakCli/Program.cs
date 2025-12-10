using System;
using System.Linq;

namespace TodoStreakCli
{
    class Program
    {
        static void Main(string[] args)
        {
            var storage = new StorageService();
            var data = storage.Load();
            var streakService = new StreakService(data);

            // Startup checks
            streakService.ProcessStartup();
            storage.Save(data);

            Console.WriteLine("=== ToDo Streak CLI ===");
            Console.WriteLine("コマンド: list, add <内容>, complete <番号>, quit");

            bool running = true;
            while (running)
            {
                Console.Write("> ");
                var line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(' ', 2);
                var command = parts[0].ToLower();
                var arg = parts.Length > 1 ? parts[1] : "";

                switch (command)
                {
                    case "quit":
                    case "exit":
                        running = false;
                        break;

                    case "list":
                    case "ls":
                        ShowStatus(data);
                        break;

                    case "add":
                        if (string.IsNullOrWhiteSpace(arg))
                        {
                            Console.WriteLine("エラー: タスク内容を入力してください。");
                            break;
                        }
                        if (data.Tasks.Count >= 3)
                        {
                            Console.WriteLine("エラー: タスクは3つまでしか登録できません。何かを完了させてください。");
                        }
                        else
                        {
                            data.Tasks.Add(arg);
                            storage.Save(data);
                            Console.WriteLine($"追加しました: {arg}");
                        }
                        break;

                    case "complete":
                        if (int.TryParse(arg, out int index) && index >= 1 && index <= data.Tasks.Count)
                        {
                            var removed = data.Tasks[index - 1];
                            data.Tasks.RemoveAt(index - 1);
                            Console.WriteLine($"完了: {removed}");

                            streakService.CompleteTask();
                            storage.Save(data);
                        }
                        else
                        {
                            Console.WriteLine("エラー: 無効なタスク番号です。listで確認してください。");
                        }
                        break;

                    default:
                        Console.WriteLine("不明なコマンドです。");
                        break;
                }
            }
        }

        static void ShowStatus(TodoData data)
        {
            Console.WriteLine($"\n[ステータス] Streak: {data.CurrentStreak}日 | フリーズ: {data.FreezeCount}個");
            Console.WriteLine("--------------------------------");
            if (data.Tasks.Count == 0)
            {
                Console.WriteLine("(タスクはありません)");
            }
            else
            {
                for (int i = 0; i < data.Tasks.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {data.Tasks[i]}");
                }
            }
            Console.WriteLine("--------------------------------");
        }
    }
}
