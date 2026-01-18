using MongoDB.Driver;
using Products.Domain.Entities;
using Products.Domain.Repositories;
using EventBus.Abstractions;

namespace Products.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly IMongoCollection<Product> _products;
    private readonly IDomainEventDispatcher _domainEventDispatcher;

    public ProductRepository(IMongoDatabase database, IDomainEventDispatcher domainEventDispatcher)
    {
        _products = database.GetCollection<Product>("products");
        _domainEventDispatcher = domainEventDispatcher;

        // Create indexes
        CreateIndexes();
    }

    public async Task<Product?> GetByIdAsync(string id)
    {
        return await _products.Find(p => p.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Product?> GetBySkuAsync(string sku)
    {
        return await _products.Find(p => p.SKU == sku).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _products.Find(_ => true).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetByCategoryIdAsync(string categoryId)
    {
        return await _products.Find(p => p.CategoryId == categoryId).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetByBrandIdAsync(string brandId)
    {
        return await _products.Find(p => p.BrandId == brandId).ToListAsync();
    }

    public async Task<IEnumerable<Product>> SearchAsync(string searchTerm)
    {
        var filter = Builders<Product>.Filter.Or(
            Builders<Product>.Filter.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
            Builders<Product>.Filter.Regex(p => p.Description, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i"))
        );
        return await _products.Find(filter).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetFeaturedProductsAsync()
    {
        return await _products.Find(p => p.IsFeatured).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetDiscountedProductsAsync()
    {
        return await _products.Find(p => p.DiscountPercentage > 0).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetNewProductsAsync(int count = 10)
    {
        return await _products.Find(_ => true)
            .SortByDescending(p => p.CreatedAt)
            .Limit(count)
            .ToListAsync();
    }

    public async Task<bool> ExistsBySkuAsync(string sku)
    {
        return await _products.Find(p => p.SKU == sku).AnyAsync();
    }

    public async Task CreateAsync(Product product)
    {
        await _products.InsertOneAsync(product);
        
        // Dispatch domain events
        await _domainEventDispatcher.DispatchEventsAsync("products.product.created", product);
    }

    public async Task UpdateAsync(Product product)
    {
        await _products.ReplaceOneAsync(p => p.Id == product.Id, product);
        
        // Dispatch domain events
        await _domainEventDispatcher.DispatchEventsAsync("products.product.updated", product);
    }

    public async Task DeleteAsync(string id)
    {
        await _products.DeleteOneAsync(p => p.Id == id);
    }

    private void CreateIndexes()
    {
        var skuIndex = new CreateIndexModel<Product>(
            Builders<Product>.IndexKeys.Ascending(p => p.SKU),
            new CreateIndexOptions { Unique = true });

        var nameIndex = new CreateIndexModel<Product>(
            Builders<Product>.IndexKeys.Ascending(p => p.Name));

        var categoryIndex = new CreateIndexModel<Product>(
            Builders<Product>.IndexKeys.Ascending(p => p.CategoryId));

        var brandIndex = new CreateIndexModel<Product>(
            Builders<Product>.IndexKeys.Ascending(p => p.BrandId));

        var featuredIndex = new CreateIndexModel<Product>(
            Builders<Product>.IndexKeys.Ascending(p => p.IsFeatured));

        var discountIndex = new CreateIndexModel<Product>(
            Builders<Product>.IndexKeys.Ascending(p => p.DiscountPercentage));

        var createdAtIndex = new CreateIndexModel<Product>(
            Builders<Product>.IndexKeys.Descending(p => p.CreatedAt));

        _products.Indexes.CreateMany(new[] { 
            skuIndex, nameIndex, categoryIndex, brandIndex, 
            featuredIndex, discountIndex, createdAtIndex 
        });
    }
}