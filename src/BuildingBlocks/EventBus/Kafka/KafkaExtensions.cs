using EventBus.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace EventBus.Kafka;

public static class KafkaExtensions
{
    public static IServiceCollection AddKafkaEventBus(this IServiceCollection services)
    {
        services.AddEventBusConfiguration();
        return services;
    }

    public static IServiceCollection AddKafkaConsumer<TConsumer>(this IServiceCollection services)
        where TConsumer : class, IHostedService
    {
        services.AddEventBusConfiguration();
        services.AddHostedService<TConsumer>();
        return services;
    }

    private static IServiceCollection AddEventBusConfiguration(this IServiceCollection services)
    {
        services.AddSingleton<IEventBus, KafkaEventBus>();
        services.AddScoped<IDomainEventDispatcher, KafkaDomainEventDispatcher>();
        return services;
    }
}