using Microsoft.AspNetCore.Mvc;
using TourismNotificationSystem.Models;
using TourismNotificationSystem.Services;

namespace TourismNotificationSystem.Controllers;

public class NotificationController : Controller
{
    private readonly EmailNotificationService _email;
    private readonly INotificationSender _telegram;
    private readonly NotificationLogService _log;

    public NotificationController(EmailNotificationService email, INotificationSender telegram, NotificationLogService log)
    {
        _email = email;
        _telegram = telegram;
        _log = log;
    }

    [HttpGet]
    public IActionResult Index() => View(new NotificationViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(10_000_000)]
    public async Task<IActionResult> Index(NotificationViewModel model, CancellationToken cancellationToken)
    {
        if (model.Channel == "Email" && string.IsNullOrWhiteSpace(model.Subject))
            ModelState.AddModelError(nameof(model.Subject), "Укажите тему письма.");
        if (model.Channel is not ("Email" or "Telegram"))
            ModelState.AddModelError(nameof(model.Channel), "Выберите корректный канал отправки.");

        if (!ModelState.IsValid) return View(model);

        string result;
        string? details = null;
        try
        {
            if (model.Channel == "Email") await _email.SendAsync(model);
            else await _telegram.SendTelegramAsync(model, cancellationToken);
            result = "Успешно";
            TempData["Status"] = "Уведомление успешно отправлено.";
            TempData["StatusType"] = "success";
        }
        catch (Exception ex)
        {
            result = "Ошибка";
            details = ex.Message;
            TempData["Status"] = "Не удалось отправить уведомление: " + ex.Message;
            TempData["StatusType"] = "danger";
        }

        _log.Add(new NotificationLog
        {
            Timestamp = DateTime.Now,
            Channel = model.Channel,
            Recipient = model.Recipient,
            Result = result,
            Details = details
        });
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult History() => View(_log.GetAll());
}
