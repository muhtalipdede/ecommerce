using MongoDB.Driver;
using Shipping.Domain.Entities;
using Shipping.Domain.Repositories;
using EventBus.Abstractions;

namespace Shipping.Infrastructure.Repositories;

public class ShipmentRepository : IShipmentRepository
{
    private readonly IMongoCollection<Shipment> _shipments;
    private readonly IDomainEventDispatcher _domainEventDispatcher;

    public ShipmentRepository(IMongoDatabase database, IDomainEventDispatcher domainEventDispatcher)
    {
        _shipments = database.GetCollection<Shipment>("shipments");
        _domainEventDispatcher = domainEventDispatcher;

        // Create indexes
        CreateIndexes();
    }

    public async Task<Shipment?> GetByIdAsync(string id)
    {
        return await _shipments.Find(s => s.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Shipment?> GetByOrderIdAsync(string orderId)
    {
        return await _shipments.Find(s => s.OrderId == orderId).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Shipment>> GetByCustomerIdAsync(string customerId)
    {
        return await _shipments.Find(s => s.CustomerId == customerId).ToListAsync();
    }

    public async Task<IEnumerable<Shipment>> GetByStatusAsync(ShipmentStatus status)
    {
        return await _shipments.Find(s => s.Status == status).ToListAsync();
    }

    public async Task<IEnumerable<Shipment>> GetByCarrierAsync(string carrier)
    {
        return await _shipments.Find(s => s.Carrier == carrier).ToListAsync();
    }

    public async Task<bool> ExistsByOrderIdAsync(string orderId)
    {
        return await _shipments.Find(s => s.OrderId == orderId).AnyAsync();
    }

    public async Task CreateAsync(Shipment shipment)
    {
        await _shipments.InsertOneAsync(shipment);
        
        // Dispatch domain events
        await _domainEventDispatcher.DispatchEventsAsync("shipping.shipment.created", shipment);
    }

    public async Task UpdateAsync(Shipment shipment)
    {
        await _shipments.ReplaceOneAsync(s => s.Id == shipment.Id, shipment);
        
        // Dispatch domain events based on shipment status
        await _domainEventDispatcher.DispatchEventsAsync("shipping.shipment.updated", shipment);
    }

    public async Task DeleteAsync(string id)
    {
        await _shipments.DeleteOneAsync(s => s.Id == id);
    }

    private void CreateIndexes()
    {
        var orderIdIndex = new CreateIndexModel<Shipment>(
            Builders<Shipment>.IndexKeys.Ascending(s => s.OrderId),
            new CreateIndexOptions { Unique = true });

        var customerIdIndex = new CreateIndexModel<Shipment>(
            Builders<Shipment>.IndexKeys.Ascending(s => s.CustomerId));

        var statusIndex = new CreateIndexModel<Shipment>(
            Builders<Shipment>.IndexKeys.Ascending(s => s.Status));

        var carrierIndex = new CreateIndexModel<Shipment>(
            Builders<Shipment>.IndexKeys.Ascending(s => s.Carrier));

        var trackingNumberIndex = new CreateIndexModel<Shipment>(
            Builders<Shipment>.IndexKeys.Ascending(s => s.TrackingNumber));

        var createdAtIndex = new CreateIndexModel<Shipment>(
            Builders<Shipment>.IndexKeys.Descending(s => s.CreatedAt));

        _shipments.Indexes.CreateMany(new[] { 
            orderIdIndex, customerIdIndex, statusIndex, 
            carrierIndex, trackingNumberIndex, createdAtIndex 
        });
    }
}