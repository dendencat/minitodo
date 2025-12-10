using System;
using System.IO;
using System.Text.Json;

namespace TodoStreakCli
{
    public class StorageService
    {
        private const string FileName = "tasks.json";
        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions { WriteIndented = true };

        public TodoData Load()
        {
            if (!File.Exists(FileName))
            {
                return new TodoData();
            }

            try
            {
                string json = File.ReadAllText(FileName);
                var data = JsonSerializer.Deserialize<TodoData>(json, _options);
                return data ?? new TodoData();
            }
            catch
            {
                // In case of corruption, start fresh or could backup.
                // For this simple app, starting fresh is acceptable but ideally we warn.
                return new TodoData();
            }
        }

        public void Save(TodoData data)
        {
            string json = JsonSerializer.Serialize(data, _options);
            File.WriteAllText(FileName, json);
        }
    }
}
