using MongoDB.Driver;
using Payments.Domain.Entities;
using Payments.Domain.Repositories;
using EventBus.Abstractions;

namespace Payments.Infrastructure.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly IMongoCollection<Payment> _collection;
    private readonly IDomainEventDispatcher _domainEventDispatcher;

    public PaymentRepository(IMongoDatabase database, IDomainEventDispatcher domainEventDispatcher)
    {
        _collection = database.GetCollection<Payment>("payments");
        _domainEventDispatcher = domainEventDispatcher;
        
        // Create indexes
        CreateIndexes();
    }

    public async Task<Payment?> GetByIdAsync(string id)
    {
        return await _collection.Find(p => p.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Payment?> GetByOrderIdAsync(string orderId)
    {
        return await _collection.Find(p => p.OrderId == orderId).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Payment>> GetByCustomerIdAsync(string customerId)
    {
        return await _collection.Find(p => p.CustomerId == customerId).ToListAsync();
    }

    public async Task<IEnumerable<Payment>> GetByStatusAsync(PaymentStatus status)
    {
        return await _collection.Find(p => p.Status == status).ToListAsync();
    }

    public async Task CreateAsync(Payment payment)
    {
        await _collection.InsertOneAsync(payment);
        
        // Dispatch domain events
        await _domainEventDispatcher.DispatchEventsAsync("payments.payment.created", payment);
    }

    public async Task UpdateAsync(Payment payment)
    {
        await _collection.ReplaceOneAsync(p => p.Id == payment.Id, payment);
        
        // Dispatch domain events based on payment status
        await _domainEventDispatcher.DispatchEventsAsync("payments.payment.updated", payment);
    }

    public async Task DeleteAsync(string id)
    {
        await _collection.DeleteOneAsync(p => p.Id == id);
    }

    private void CreateIndexes()
    {
        var indexKeysDefinition = Builders<Payment>.IndexKeys;
        
        // Index on OrderId for fast lookup
        var orderIdIndex = new CreateIndexModel<Payment>(
            indexKeysDefinition.Ascending(x => x.OrderId)
        );

        // Index on CustomerId for customer payment history
        var customerIdIndex = new CreateIndexModel<Payment>(
            indexKeysDefinition.Ascending(x => x.CustomerId)
        );

        // Index on Status for status-based queries
        var statusIndex = new CreateIndexModel<Payment>(
            indexKeysDefinition.Ascending(x => x.Status)
        );

        // Compound index on CustomerId and Status
        var customerStatusIndex = new CreateIndexModel<Payment>(
            indexKeysDefinition
                .Ascending(x => x.CustomerId)
                .Ascending(x => x.Status)
        );

        _collection.Indexes.CreateMany(new[]
        {
            orderIdIndex,
            customerIdIndex,
            statusIndex,
            customerStatusIndex
        });
    }
}