using EventBus.Kafka;
using MongoDB.Driver;
using Orders.Application.Services;
using Orders.Application.Services.Interfaces;
using Orders.Domain.Repositories;
using Orders.Infrastructure.Repositories;
using Orders.Infrastructure.EventConsumers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("MongoDB");
var databaseName = builder.Configuration["MongoDB:DatabaseName"];

builder.Services.AddSingleton<IMongoClient>(sp => new MongoClient(connectionString));
builder.Services.AddScoped(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(databaseName));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();

builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICartService, CartService>();

builder.Services.AddKafkaEventBus();

// Payment Events
builder.Services.AddKafkaConsumer<PaymentCompletedEventConsumer>();
builder.Services.AddKafkaConsumer<PaymentFailedEventConsumer>();

// Shipping Events  
builder.Services.AddKafkaConsumer<ShipmentCreatedEventConsumer>();
builder.Services.AddKafkaConsumer<ShipmentInTransitEventConsumer>();
builder.Services.AddKafkaConsumer<ShipmentDeliveredEventConsumer>();

var app = builder.Build();
app.UseAuthorization();
app.MapControllers();
await app.RunAsync();
