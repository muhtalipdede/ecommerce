using EventBus.Kafka;
using Events.Orders;
using Products.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Products.Infrastructure.EventConsumers;

public class OrderCreatedEventConsumer : KafkaConsumerService<OrderCreatedEvent>
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    
    public OrderCreatedEventConsumer(IServiceScopeFactory serviceScopeFactory) : base("orders.order.created")
    {
        _serviceScopeFactory = serviceScopeFactory;
    }
    
    protected override async Task HandleEventAsync(OrderCreatedEvent @event)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var productRepository = scope.ServiceProvider.GetRequiredService<IProductRepository>();
        
        foreach (var item in @event.Items)
        {
            var product = await productRepository.GetByIdAsync(item.ProductId);
            if (product != null)
            {
                product.DecreaseStock(item.Quantity);
                await productRepository.UpdateAsync(product);
            }
        }
    }
}