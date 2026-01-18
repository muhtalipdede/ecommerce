using MongoDB.Driver;
using Orders.Domain.Entities;
using Orders.Domain.Repositories;
using EventBus.Abstractions;

namespace Orders.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly IMongoCollection<Order> _orders;
    private readonly IDomainEventDispatcher _domainEventDispatcher;

    public OrderRepository(IMongoDatabase database, IDomainEventDispatcher domainEventDispatcher)
    {
        _orders = database.GetCollection<Order>("orders");
        _domainEventDispatcher = domainEventDispatcher;
        CreateIndexes();
    }

    public async Task<Order?> GetByIdAsync(string id)
    {
        return await _orders.Find(o => o.Id == id).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Order>> GetByCustomerIdAsync(string customerId)
    {
        return await _orders.Find(o => o.CustomerId == customerId).ToListAsync();
    }

    public async Task<IEnumerable<Order>> GetByStatusAsync(OrderStatus status)
    {
        return await _orders.Find(o => o.Status == status).ToListAsync();
    }

    public async Task CreateAsync(Order order)
    {
        await _orders.InsertOneAsync(order);
        
        // Dispatch domain events
        await _domainEventDispatcher.DispatchEventsAsync("orders.order.created", order);
    }

    public async Task UpdateAsync(Order order)
    {
        await _orders.ReplaceOneAsync(o => o.Id == order.Id, order);
        
        // Dispatch domain events based on order status
        await _domainEventDispatcher.DispatchEventsAsync("orders.order.updated", order);
    }

    public async Task DeleteAsync(string id)
    {
        await _orders.DeleteOneAsync(o => o.Id == id);
    }

    private void CreateIndexes()
    {
        var customerIdIndex = new CreateIndexModel<Order>(
            Builders<Order>.IndexKeys.Ascending(o => o.CustomerId));

        var statusIndex = new CreateIndexModel<Order>(
            Builders<Order>.IndexKeys.Ascending(o => o.Status));

        var createdAtIndex = new CreateIndexModel<Order>(
            Builders<Order>.IndexKeys.Descending(o => o.CreatedAt));

        _orders.Indexes.CreateMany(new[] { customerIdIndex, statusIndex, createdAtIndex });
    }
}