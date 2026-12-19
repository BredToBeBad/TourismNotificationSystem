using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TourismNotificationSystem.Models;

namespace TourismNotificationSystem.Services;

public class TelegramNotificationService : INotificationSender
{
    private readonly HttpClient _http;
    private readonly TelegramSettings _settings;
    public TelegramNotificationService(HttpClient http, IOptions<TelegramSettings> settings)
    {
        _http = http;
        _settings = settings.Value;
    }

    public async Task SendTelegramAsync(NotificationViewModel model, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.BotToken) || _settings.BotToken.StartsWith("REPLACE_", StringComparison.Ordinal))
            throw new InvalidOperationException("Укажите токен Telegram-бота в appsettings.json.");

        var baseUrl = _settings.ApiBaseUrl.TrimEnd('/');
        if (model.Attachment is { Length: > 0 })
        {
            using var form = new MultipartFormDataContent();
            form.Add(new StringContent(model.Recipient), "chat_id");
            form.Add(new StringContent(model.Message), "caption");
            var stream = model.Attachment.OpenReadStream();
            var content = new StreamContent(stream);
            content.Headers.ContentType = new MediaTypeHeaderValue(
                string.IsNullOrWhiteSpace(model.Attachment.ContentType) ? "application/octet-stream" : model.Attachment.ContentType);
            form.Add(content, "document", Path.GetFileName(model.Attachment.FileName));
            using var response = await _http.PostAsync($"{baseUrl}/bot{_settings.BotToken}/sendDocument", form, cancellationToken);
            await EnsureSuccess(response);
        }
        else
        {
            var payload = JsonSerializer.Serialize(new { chat_id = model.Recipient, text = model.Message });
            using var response = await _http.PostAsync($"{baseUrl}/bot{_settings.BotToken}/sendMessage",
                new StringContent(payload, Encoding.UTF8, "application/json"), cancellationToken);
            await EnsureSuccess(response);
        }
    }

    private static async Task EnsureSuccess(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Telegram API вернул ошибку {(int)response.StatusCode}: {body}");
        using var json = JsonDocument.Parse(body);
        if (json.RootElement.TryGetProperty("ok", out var ok) && !ok.GetBoolean())
            throw new InvalidOperationException("Telegram не подтвердил отправку: " + body);
    }
}
