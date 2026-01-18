using Domain;

namespace Events.Products;

public class ProductUpdatedEvent : DomainEvent
{
    public string ProductId { get; }
    public string Name { get; }
    public string SKU { get; }
    public string CategoryId { get; }
    public string BrandId { get; }
    public decimal Price { get; }
    public int StockQuantity { get; }

    public ProductUpdatedEvent(string productId, string name, string sku, string categoryId, string brandId, decimal price, int stockQuantity)
    {
        ProductId = productId;
        Name = name;
        SKU = sku;
        CategoryId = categoryId;
        BrandId = brandId;
        Price = price;
        StockQuantity = stockQuantity;
    }
}