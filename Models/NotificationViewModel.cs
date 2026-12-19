using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TourismNotificationSystem.Models;

public class NotificationViewModel
{
    [Required]
    public string Channel { get; set; } = "Email";
    [Required, Display(Name = "Получатель")]
    public string Recipient { get; set; } = "";
    [Display(Name = "Тема письма")]
    public string? Subject { get; set; }
    [Required, StringLength(4000), Display(Name = "Текст сообщения")]
    public string Message { get; set; } = "";
    [Display(Name = "Вложение")]
    public IFormFile? Attachment { get; set; }
}
