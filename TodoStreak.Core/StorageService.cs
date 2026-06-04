using System.IO;
using System.Text.Json;

namespace TodoStreak.Core;

public class StorageService
{
    private const string DefaultFileName = "tasks.json";
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly string _filePath;

    public StorageService(string? filePath = null)
    {
        _filePath = filePath ?? DefaultFileName;
    }

    public TodoData Load()
    {
        if (!File.Exists(_filePath))
        {
            return new TodoData();
        }

        try
        {
            var json = File.ReadAllText(_filePath);
            var data = JsonSerializer.Deserialize<TodoData>(json, Options);
            return data ?? new TodoData();
        }
        catch
        {
            return new TodoData();
        }
    }

    public void Save(TodoData data)
    {
        var json = JsonSerializer.Serialize(data, Options);
        File.WriteAllText(_filePath, json);
    }
}
