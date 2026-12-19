using TourismNotificationSystem.Models;

namespace TourismNotificationSystem.Services;

public interface INotificationSender
{
    Task SendTelegramAsync(NotificationViewModel model, CancellationToken cancellationToken = default);
}
