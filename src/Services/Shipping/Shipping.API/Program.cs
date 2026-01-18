using EventBus.Kafka;
using MongoDB.Driver;
using Shipping.Domain.Repositories;
using Shipping.Infrastructure.EventConsumers;
using Shipping.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("MongoDB");
var databaseName = builder.Configuration["MongoDB:DatabaseName"];

builder.Services.AddSingleton<IMongoClient>(sp => new MongoClient(connectionString));
builder.Services.AddScoped(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(databaseName));

builder.Services.AddScoped<IShipmentRepository, ShipmentRepository>();

builder.Services.AddKafkaEventBus();

// Order Events
builder.Services.AddKafkaConsumer<OrderPaymentConfirmedEventConsumer>();

var app = builder.Build();
app.UseAuthorization();
app.MapControllers();
await app.RunAsync();
