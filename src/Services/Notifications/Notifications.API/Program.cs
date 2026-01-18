using EventBus.Kafka;
using Notifications.Infrastructure.EventConsumers;
using Notifications.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<INotificationSender, NotificationSender>();

// Identity Events
builder.Services.AddKafkaConsumer<UserCreatedEventConsumer>();
builder.Services.AddKafkaConsumer<UserLoggedInEventConsumer>();

// Order Events
builder.Services.AddKafkaConsumer<OrderCreatedEventConsumer>();
builder.Services.AddKafkaConsumer<OrderPaymentConfirmedEventConsumer>();
builder.Services.AddKafkaConsumer<OrderShippedEventConsumer>();
builder.Services.AddKafkaConsumer<OrderDeliveredEventConsumer>();

// Shipping Events
builder.Services.AddKafkaConsumer<ShipmentInTransitEventConsumer>();
builder.Services.AddKafkaConsumer<ShipmentDeliveredEventConsumer>();

var app = builder.Build();
await app.RunAsync();
