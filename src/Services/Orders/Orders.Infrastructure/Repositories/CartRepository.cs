using MongoDB.Driver;
using Orders.Domain.Entities;
using Orders.Domain.Repositories;
using EventBus.Abstractions;

namespace Orders.Infrastructure.Repositories;

public class CartRepository : ICartRepository
{
    private readonly IMongoCollection<Cart> _carts;
    private readonly IDomainEventDispatcher _domainEventDispatcher;

    public CartRepository(IMongoDatabase database, IDomainEventDispatcher domainEventDispatcher)
    {
        _carts = database.GetCollection<Cart>("carts");
        _domainEventDispatcher = domainEventDispatcher;
        CreateIndexes();
    }

    public async Task<Cart?> GetByIdAsync(string id)
    {
        return await _carts.Find(c => c.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Cart?> GetByUserIdAsync(string userId)
    {
        return await _carts.Find(c => c.UserId == userId).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Cart>> GetCartAsync()
    {
        return await _carts.Find(_ => true).ToListAsync();
    }

    public async Task CreateAsync(Cart cart)
    {
        await _carts.InsertOneAsync(cart);
        
        // Dispatch domain events
        await _domainEventDispatcher.DispatchEventsAsync("orders.cart.created", cart);
    }

    public async Task UpdateAsync(Cart cart)
    {
        await _carts.ReplaceOneAsync(c => c.Id == cart.Id, cart);
        
        // Dispatch domain events
        await _domainEventDispatcher.DispatchEventsAsync("orders.cart.updated", cart);
    }

    public async Task DeleteAsync(string id)
    {
        await _carts.DeleteOneAsync(c => c.Id == id);
    }

    private void CreateIndexes()
    {
        var indexKeysBuilder = Builders<Cart>.IndexKeys;
        var indexes = new List<CreateIndexModel<Cart>>
        {
            new CreateIndexModel<Cart>(indexKeysBuilder.Ascending(cart => cart.UserId)),
            new CreateIndexModel<Cart>(indexKeysBuilder.Ascending(cart => cart.CreatedAt))
        };

        _carts.Indexes.CreateMany(indexes);
    }
}
