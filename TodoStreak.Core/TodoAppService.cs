using System;
using System.Linq;

namespace TodoStreak.Core;

public class TodoAppService
{
    public const int MaxTasks = 3;

    private readonly StorageService _storage;
    private readonly StreakService _streakService;

    public TodoAppService(StorageService? storage = null)
    {
        _storage = storage ?? new StorageService();
        Data = _storage.Load();
        _streakService = new StreakService(Data);
    }

    public TodoData Data { get; }
    public int RemainingTaskSlots => Math.Max(0, MaxTasks - Data.Tasks.Count);

    public TodoOperationResult ProcessStartup()
    {
        var result = _streakService.ProcessStartup();
        Save();
        return result;
    }

    public TodoOperationResult AddTask(string title)
    {
        var normalizedTitle = title.Trim();
        if (string.IsNullOrWhiteSpace(normalizedTitle))
        {
            return TodoOperationResult.Fail("タスク内容を入力してください。");
        }

        if (Data.Tasks.Count >= MaxTasks)
        {
            return TodoOperationResult.Fail("タスクは3件まで登録できます。先にどれかを完了してください。");
        }

        Data.Tasks.Add(normalizedTitle);
        Save();
        return TodoOperationResult.Ok($"追加しました: {normalizedTitle}");
    }

    public TodoOperationResult CompleteTask(int zeroBasedIndex)
    {
        if (zeroBasedIndex < 0 || zeroBasedIndex >= Data.Tasks.Count)
        {
            return TodoOperationResult.Fail("指定されたタスクが見つかりません。");
        }

        var completedTask = Data.Tasks[zeroBasedIndex];
        Data.Tasks.RemoveAt(zeroBasedIndex);

        var streakResult = _streakService.CompleteTask();
        var messages = new[] { $"完了しました: {completedTask}" }.Concat(streakResult.Messages);

        Save();
        return new TodoOperationResult(streakResult.Success, messages);
    }

    public void Save()
    {
        _storage.Save(Data);
    }
}
