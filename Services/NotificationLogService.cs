using System.Text.Json;
using TourismNotificationSystem.Models;

namespace TourismNotificationSystem.Services;

public class NotificationLogService
{
    private readonly string _path = Path.Combine(AppContext.BaseDirectory, "Logs", "notifications.jsonl");
    private readonly object _sync = new();

    public void Add(NotificationLog entry)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        var line = JsonSerializer.Serialize(entry);
        lock (_sync) File.AppendAllText(_path, line + Environment.NewLine);
    }

    public IReadOnlyList<NotificationLog> GetAll()
    {
        if (!File.Exists(_path)) return Array.Empty<NotificationLog>();
        var result = new List<NotificationLog>();
        foreach (var line in File.ReadLines(_path).Reverse())
        {
            try
            {
                var item = JsonSerializer.Deserialize<NotificationLog>(line);
                if (item != null) result.Add(item);
            }
            catch (JsonException) { /* пропуск повреждённой записи */ }
        }
        return result;
    }
}
