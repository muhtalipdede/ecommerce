using EventBus.Kafka;
using MongoDB.Driver;
using Products.Application.Services;
using Products.Application.Services.Interfaces;
using Products.Domain.Repositories;
using Products.Infrastructure.Repositories;
using Products.Infrastructure.EventConsumers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("MongoDB");
var databaseName = builder.Configuration["MongoDB:DatabaseName"];

builder.Services.AddSingleton<IMongoClient>(sp => new MongoClient(connectionString));
builder.Services.AddScoped(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(databaseName));

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IBrandRepository, BrandRepository>();

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IBrandService, BrandService>();

builder.Services.AddKafkaEventBus();

// Order Events
builder.Services.AddKafkaConsumer<OrderCreatedEventConsumer>();
builder.Services.AddKafkaConsumer<OrderCancelledEventConsumer>();

var app = builder.Build();
app.UseAuthorization();
app.MapControllers();
await app.RunAsync();
