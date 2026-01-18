using EventBus.Kafka;
using Events.Identity;
using Notifications.Infrastructure.Services;

namespace Notifications.Infrastructure.EventConsumers;

public class UserCreatedEventConsumer : KafkaConsumerService<UserCreatedEvent>
{
    private readonly INotificationSender _notificationSender;
    public UserCreatedEventConsumer(INotificationSender notificationSender) : base("identity.user.created")
    {
        _notificationSender = notificationSender;
    }
    protected override async Task HandleEventAsync(UserCreatedEvent @event)
    {
        await _notificationSender.SendEmailAsync(@event.Email, "Welcome!", $"Hello {@event.FirstName}, welcome to our platform!");
    }
}