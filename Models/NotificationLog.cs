namespace TourismNotificationSystem.Models;

public class NotificationLog
{
    public DateTime Timestamp { get; set; }
    public string Channel { get; set; } = "";
    public string Recipient { get; set; } = "";
    public string Result { get; set; } = "";
    public string? Details { get; set; }
}
