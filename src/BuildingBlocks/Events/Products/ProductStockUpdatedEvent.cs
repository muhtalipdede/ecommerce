using Domain;

namespace Events.Products;

public class ProductStockUpdatedEvent : DomainEvent
{
    public string ProductId { get; }
    public string SKU { get; }
    public int StockQuantity { get; }
    public DateTime LastStockUpdate { get; }

    public ProductStockUpdatedEvent(string productId, string sku, int stockQuantity, DateTime lastStockUpdate)
    {
        ProductId = productId;
        SKU = sku;
        StockQuantity = stockQuantity;
        LastStockUpdate = lastStockUpdate;
    }
}