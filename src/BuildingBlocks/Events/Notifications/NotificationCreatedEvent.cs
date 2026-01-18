using Domain;

namespace Events.Notifications;

public class NotificationCreatedEvent : DomainEvent
{
    public string NotificationId { get; }
    public string CustomerId { get; }
    public string Type { get; }
    public string Subject { get; }
    public string Content { get; }

    public NotificationCreatedEvent(string notificationId, string customerId, string type, string subject, string content)
    {
        NotificationId = notificationId;
        CustomerId = customerId;
        Type = type;
        Subject = subject;
        Content = content;
    }
}