using EventBus.Kafka;
using Events.Orders;
using Products.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Products.Infrastructure.EventConsumers;

public class OrderCancelledEventConsumer : KafkaConsumerService<OrderCancelledEvent>
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    
    public OrderCancelledEventConsumer(IServiceScopeFactory serviceScopeFactory) : base("orders.order.cancelled")
    {
        _serviceScopeFactory = serviceScopeFactory;
    }
    
    protected override async Task HandleEventAsync(OrderCancelledEvent @event)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var productRepository = scope.ServiceProvider.GetRequiredService<IProductRepository>();
        
        // Restore product stock for cancelled order items
        foreach (var item in @event.Items)
        {
            var product = await productRepository.GetByIdAsync(item.ProductId);
            if (product != null)
            {
                product.IncreaseStock(item.Quantity);
                await productRepository.UpdateAsync(product);
            }
        }
    }
}