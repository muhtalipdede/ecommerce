using EventBus.Kafka;
using Events.Payments;
using Orders.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Orders.Infrastructure.EventConsumers;

public class PaymentCompletedEventConsumer : KafkaConsumerService<PaymentCompletedEvent>
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    
    public PaymentCompletedEventConsumer(IServiceScopeFactory serviceScopeFactory) : base("payments.payment.completed")
    {
        _serviceScopeFactory = serviceScopeFactory;
    }
    
    protected override async Task HandleEventAsync(PaymentCompletedEvent @event)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var orderRepository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
        
        var order = await orderRepository.GetByIdAsync(@event.OrderId);
        if (order != null)
        {
            await orderRepository.UpdateAsync(order);
        }
    }
}