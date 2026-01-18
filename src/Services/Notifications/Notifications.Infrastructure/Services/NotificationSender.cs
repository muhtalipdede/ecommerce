namespace Notifications.Infrastructure.Services;

public class NotificationSender : INotificationSender
{
    public async Task SendEmailAsync(string email, string subject, string content)
    {
        await Task.Delay(100);
        
        Console.WriteLine($"Sending email to {email}");
        Console.WriteLine($"Subject: {subject}");
        Console.WriteLine($"Content: {content}");
    }

    public async Task SendSmsAsync(string phoneNumber, string message)
    {
        await Task.Delay(100);
        
        Console.WriteLine($"Sending SMS to {phoneNumber}");
        Console.WriteLine($"Message: {message}");
        
        // Simulate success/failure
        if (phoneNumber.Contains("invalid"))
        {
            throw new InvalidOperationException("Invalid phone number");
        }
    }

    public async Task SendPushNotificationAsync(string userId, string title, string message)
    {
        await Task.Delay(100);
        
        Console.WriteLine($"Sending push notification to user {userId}");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Message: {message}");
    }

    public async Task SendInAppNotificationAsync(string userId, string message)
    {
        await Task.Delay(50);
        
        Console.WriteLine($"Sending in-app notification to user {userId}");
        Console.WriteLine($"Message: {message}");
    }
}