using EventBus.Kafka;
using Events.Identity;
using Notifications.Infrastructure.Services;

namespace Notifications.Infrastructure.EventConsumers;

public class UserLoggedInEventConsumer : KafkaConsumerService<UserLoggedInEvent>
{
    private readonly INotificationSender _notificationSender;
    public UserLoggedInEventConsumer(INotificationSender notificationSender) : base("identity.user.loggedin")
    {
        _notificationSender = notificationSender;
    }
    protected override async Task HandleEventAsync(UserLoggedInEvent @event)
    {
        await _notificationSender.SendEmailAsync(@event.Email, "Welcome!", $"Hello {@event.FirstName}, welcome to our platform!");
    }
}