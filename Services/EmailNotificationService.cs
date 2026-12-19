using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using TourismNotificationSystem.Models;

namespace TourismNotificationSystem.Services;

public class EmailNotificationService
{
    private readonly EmailSettings _settings;
    public EmailNotificationService(IOptions<EmailSettings> settings) => _settings = settings.Value;

    public async Task SendAsync(NotificationViewModel model)
    {
        if (string.IsNullOrWhiteSpace(_settings.SmtpHost) ||
            _settings.Username.Contains("example.com", StringComparison.OrdinalIgnoreCase) ||
            _settings.Password.StartsWith("REPLACE_", StringComparison.Ordinal))
            throw new InvalidOperationException("Настройте SMTP-параметры в appsettings.json перед отправкой.");

        using var mail = new MailMessage
        {
            From = new MailAddress(_settings.FromAddress, _settings.FromName),
            Subject = model.Subject ?? "",
            Body = model.Message,
            IsBodyHtml = false
        };
        mail.To.Add(model.Recipient);
        if (model.Attachment is { Length: > 0 })
        {
            var stream = model.Attachment.OpenReadStream();
            mail.Attachments.Add(new Attachment(stream, Path.GetFileName(model.Attachment.FileName)));
        }
        using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
        {
            EnableSsl = _settings.UseSsl,
            Credentials = new NetworkCredential(_settings.Username, _settings.Password)
        };
        await client.SendMailAsync(mail);
    }
}
