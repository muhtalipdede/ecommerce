namespace Notifications.Infrastructure.Services;

public interface INotificationSender
{
    Task SendEmailAsync(string email, string subject, string content);
    Task SendSmsAsync(string phoneNumber, string message);
    Task SendPushNotificationAsync(string userId, string title, string message);
    Task SendInAppNotificationAsync(string userId, string message);
}