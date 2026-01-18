using Domain;

namespace Events.Notifications;

public class NotificationSentEvent : DomainEvent
{
    public string NotificationId { get; }
    public string CustomerId { get; }
    public string Channel { get; }
    public DateTime SentAt { get; }

    public NotificationSentEvent(string notificationId, string customerId, string channel, DateTime sentAt)
    {
        NotificationId = notificationId;
        CustomerId = customerId;
        Channel = channel;
        SentAt = sentAt;
    }
}