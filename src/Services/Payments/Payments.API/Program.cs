using EventBus.Kafka;
using MongoDB.Driver;
using Payments.Application.Services;
using Payments.Domain.Repositories;
using Payments.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("MongoDB");
var databaseName = builder.Configuration["MongoDB:DatabaseName"];

builder.Services.AddSingleton<IMongoClient>(sp => new MongoClient(connectionString));
builder.Services.AddScoped(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(databaseName));

builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

builder.Services.AddScoped<IPaymentService, PaymentService>();

builder.Services.AddKafkaEventBus();

var app = builder.Build();
app.UseAuthorization();
app.MapControllers();
await app.RunAsync();
