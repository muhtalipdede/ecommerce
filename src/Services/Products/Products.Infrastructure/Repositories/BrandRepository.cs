using MongoDB.Driver;
using Products.Domain.Entities;
using Products.Domain.Repositories;
using EventBus.Abstractions;

namespace Products.Infrastructure.Repositories;

public class BrandRepository : IBrandRepository
{
    private readonly IMongoCollection<Brand> _brands;
    private readonly IDomainEventDispatcher _domainEventDispatcher;

    public BrandRepository(IMongoDatabase database, IDomainEventDispatcher domainEventDispatcher)
    {
        _brands = database.GetCollection<Brand>("brands");
        _domainEventDispatcher = domainEventDispatcher;

        // Create indexes
        CreateIndexes();
    }

    public async Task<Brand?> GetByIdAsync(string id)
    {
        return await _brands.Find(b => b.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Brand?> GetByNameAsync(string name)
    {
        return await _brands.Find(b => b.Name == name).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Brand>> GetAllAsync()
    {
        return await _brands.Find(_ => true).ToListAsync();
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await _brands.Find(b => b.Name == name).AnyAsync();
    }

    public async Task CreateAsync(Brand brand)
    {
        await _brands.InsertOneAsync(brand);
        
        // Dispatch domain events
        await _domainEventDispatcher.DispatchEventsAsync("products.brand.created", brand);
    }

    public async Task UpdateAsync(Brand brand)
    {
        await _brands.ReplaceOneAsync(b => b.Id == brand.Id, brand);
        
        // Dispatch domain events
        await _domainEventDispatcher.DispatchEventsAsync("products.brand.updated", brand);
    }

    public async Task DeleteAsync(string id)
    {
        await _brands.DeleteOneAsync(b => b.Id == id);
    }

    private void CreateIndexes()
    {
        var nameIndex = new CreateIndexModel<Brand>(
            Builders<Brand>.IndexKeys.Ascending(b => b.Name),
            new CreateIndexOptions { Unique = true });

        _brands.Indexes.CreateMany(new[] { nameIndex });
    }
}