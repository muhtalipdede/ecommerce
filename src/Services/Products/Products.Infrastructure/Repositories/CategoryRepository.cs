using MongoDB.Driver;
using Products.Domain.Entities;
using Products.Domain.Repositories;
using EventBus.Abstractions;

namespace Products.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly IMongoCollection<Category> _categories;
    private readonly IDomainEventDispatcher _domainEventDispatcher;

    public CategoryRepository(IMongoDatabase database, IDomainEventDispatcher domainEventDispatcher)
    {
        _categories = database.GetCollection<Category>("categories");
        _domainEventDispatcher = domainEventDispatcher;

        // Create indexes
        CreateIndexes();
    }

    public async Task<Category?> GetByIdAsync(string id)
    {
        return await _categories.Find(c => c.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Category?> GetByNameAsync(string name)
    {
        return await _categories.Find(c => c.Name == name).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _categories.Find(_ => true).ToListAsync();
    }

    public async Task<IEnumerable<Category>> GetByParentIdAsync(string? parentId)
    {
        return await _categories.Find(c => c.ParentId == parentId).ToListAsync();
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await _categories.Find(c => c.Name == name).AnyAsync();
    }

    public async Task CreateAsync(Category category)
    {
        await _categories.InsertOneAsync(category);
        
        // Dispatch domain events
        await _domainEventDispatcher.DispatchEventsAsync("products.category.created", category);
    }

    public async Task UpdateAsync(Category category)
    {
        await _categories.ReplaceOneAsync(c => c.Id == category.Id, category);
        
        // Dispatch domain events
        await _domainEventDispatcher.DispatchEventsAsync("products.category.updated", category);
    }

    public async Task DeleteAsync(string id)
    {
        await _categories.DeleteOneAsync(c => c.Id == id);
    }

    private void CreateIndexes()
    {
        var nameIndex = new CreateIndexModel<Category>(
            Builders<Category>.IndexKeys.Ascending(c => c.Name),
            new CreateIndexOptions { Unique = true });

        var parentIdIndex = new CreateIndexModel<Category>(
            Builders<Category>.IndexKeys.Ascending(c => c.ParentId));

        _categories.Indexes.CreateMany(new[] { nameIndex, parentIdIndex });
    }
}