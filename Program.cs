using TourismNotificationSystem.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Bind configuration sections to the settings classes used by the services.
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.Configure<TelegramSettings>(
    builder.Configuration.GetSection("TelegramSettings"));

// Notification services.
builder.Services.AddHttpClient<INotificationSender, TelegramNotificationService>();
builder.Services.AddTransient<EmailNotificationService>();
builder.Services.AddSingleton<NotificationLogService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Notification}/{action=Index}/{id?}");

app.Run();
