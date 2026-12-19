using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using TourismNotificationSystem.Models;

namespace TourismNotificationSystem.Services;

public class EmailNotificationService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailNotificationService> _logger;

    public EmailNotificationService(
        IOptions<EmailSettings> settings,
        ILogger<EmailNotificationService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendAsync(NotificationViewModel model)
    {
        if (string.IsNullOrWhiteSpace(_settings.SmtpHost) ||
            _settings.SmtpHost.Contains("example.com", StringComparison.OrdinalIgnoreCase) ||
            _settings.SmtpPort <= 0 ||
            string.IsNullOrWhiteSpace(_settings.Username) ||
            _settings.Username.Contains("example.com", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(_settings.Password) ||
            _settings.Password.StartsWith("REPLACE_", StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(_settings.FromAddress))
        {
            throw new InvalidOperationException(
                "Настройте SMTP-параметры в разделе EmailSettings конфигурации приложения.");
        }

        if (!MailAddress.TryCreate(model.Recipient, out _))
        {
            throw new InvalidOperationException(
                "Указан некорректный адрес электронной почты получателя.");
        }

        using var mail = new MailMessage
        {
            From = new MailAddress(_settings.FromAddress, _settings.FromName),
            Subject = model.Subject ?? string.Empty,
            Body = model.Message,
            IsBodyHtml = false
        };

        mail.To.Add(model.Recipient);

        if (model.Attachment is { Length: > 0 })
        {
            var stream = model.Attachment.OpenReadStream();
            mail.Attachments.Add(
                new Attachment(stream, Path.GetFileName(model.Attachment.FileName)));
        }

        using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
        {
            EnableSsl = _settings.UseSsl,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(
                _settings.Username,
                _settings.Password),
            DeliveryMethod = SmtpDeliveryMethod.Network,
            Timeout = 20000
        };

        try
        {
            await client.SendMailAsync(mail);

            _logger.LogInformation(
                "Email successfully sent to {Recipient}",
                model.Recipient);
        }
        catch (SmtpException ex)
        {
            _logger.LogError(
                ex,
                "SMTP error while sending email to {Recipient}",
                model.Recipient);

            throw new InvalidOperationException(
                $"Не удалось отправить письмо через SMTP. Проверьте сервер, порт, SSL и учётные данные. Подробности: {ex.Message}",
                ex);
        }
    }
}
