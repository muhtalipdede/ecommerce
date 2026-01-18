using Domain;
using Events.Products;

namespace Products.Domain.Entities;

public class Product : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string SKU { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public decimal OriginalPrice { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    public int StockQuantity { get; private set; }
    public string CategoryId { get; private set; } = string.Empty;
    public string BrandId { get; private set; } = string.Empty;
    public List<string> ImageUrls { get; private set; } = new();
    public ProductStatus Status { get; private set; }
    public bool IsFeatured { get; private set; }
    public bool IsDigital { get; private set; }
    public decimal? Weight { get; private set; }
    public ProductDimensions? Dimensions { get; private set; }
    public List<string> Tags { get; private set; } = new();
    public Dictionary<string, string> Specifications { get; private set; } = new();
    public int ViewCount { get; private set; }
    public int SalesCount { get; private set; }
    public DateTime? LastStockUpdate { get; private set; }

    private Product() { } // For MongoDB

    public Product(
        string name, 
        string description, 
        string sku, 
        decimal price, 
        int stockQuantity,
        string categoryId,
        string brandId)
    {
        Name = name;
        Description = description;
        SKU = sku;
        Price = price;
        OriginalPrice = price;
        StockQuantity = stockQuantity;
        CategoryId = categoryId;
        BrandId = brandId;
        Status = ProductStatus.Draft;
        IsFeatured = false;
        IsDigital = false;
        ViewCount = 0;
        SalesCount = 0;
        LastStockUpdate = DateTime.UtcNow;
        
        ProductCreatedEvent();
    }

    public void UpdateBasicInfo(string name, string description, decimal price)
    {
        Name = name;
        Description = description;
        Price = price;
        SetUpdatedAt();
        
        ProductUpdatedEvent();
    }

    public void UpdateStock(int quantity)
    {
        StockQuantity = quantity;
        LastStockUpdate = DateTime.UtcNow;
        SetUpdatedAt();
        
        ProductStockUpdatedEvent();
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(quantity));

        StockQuantity += quantity;
        LastStockUpdate = DateTime.UtcNow;
        SetUpdatedAt();
        
        ProductStockUpdatedEvent();
    }

    public void RemoveStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(quantity));

        if (StockQuantity < quantity)
            throw new InvalidOperationException("Insufficient stock");

        StockQuantity -= quantity;
        LastStockUpdate = DateTime.UtcNow;
        SetUpdatedAt();
        
        ProductStockUpdatedEvent();
    }

    public void SetDiscount(decimal discountPercentage)
    {
        if (discountPercentage < 0 || discountPercentage > 100)
            throw new ArgumentException("Discount percentage must be between 0 and 100", nameof(discountPercentage));

        DiscountPercentage = discountPercentage;
        SetUpdatedAt();
    }

    public void ClearDiscount()
    {
        DiscountPercentage = 0;
        SetUpdatedAt();
    }

    public void SetFeatured(bool isFeatured)
    {
        IsFeatured = isFeatured;
        SetUpdatedAt();
    }

    public void SetStatus(ProductStatus status)
    {
        Status = status;
        SetUpdatedAt();
    }

    public void AddImage(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            throw new ArgumentException("Image URL cannot be empty", nameof(imageUrl));

        if (!ImageUrls.Contains(imageUrl))
        {
            ImageUrls.Add(imageUrl);
            SetUpdatedAt();
        }
    }

    public void RemoveImage(string imageUrl)
    {
        if (ImageUrls.Contains(imageUrl))
        {
            ImageUrls.Remove(imageUrl);
            SetUpdatedAt();
        }
    }

    public void AddTag(string tag)
    {
        if (string.IsNullOrWhiteSpace(tag))
            throw new ArgumentException("Tag cannot be empty", nameof(tag));

        if (!Tags.Contains(tag.ToLowerInvariant()))
        {
            Tags.Add(tag.ToLowerInvariant());
            SetUpdatedAt();
        }
    }

    public void RemoveTag(string tag)
    {
        if (Tags.Contains(tag.ToLowerInvariant()))
        {
            Tags.Remove(tag.ToLowerInvariant());
            SetUpdatedAt();
        }
    }

    public void SetSpecification(string key, string value)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Specification key cannot be empty", nameof(key));

        Specifications[key] = value;
        SetUpdatedAt();
    }

    public void RemoveSpecification(string key)
    {
        if (Specifications.ContainsKey(key))
        {
            Specifications.Remove(key);
            SetUpdatedAt();
        }
    }

    public void SetDimensions(decimal length, decimal width, decimal height)
    {
        Dimensions = new ProductDimensions(length, width, height);
        SetUpdatedAt();
    }

    public void SetWeight(decimal weight)
    {
        if (weight < 0)
            throw new ArgumentException("Weight cannot be negative", nameof(weight));

        Weight = weight;
        SetUpdatedAt();
    }

    public void IncrementViewCount()
    {
        ViewCount++;
        SetUpdatedAt();
    }

    public void IncrementSalesCount(int quantity = 1)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(quantity));

        SalesCount += quantity;
        SetUpdatedAt();
    }

    public decimal GetDiscountedPrice()
    {
        if (DiscountPercentage == 0)
            return Price;

        return Price - (Price * DiscountPercentage / 100);
    }

    public bool IsInStock()
    {
        return StockQuantity > 0;
    }

    public bool IsAvailable()
    {
        return Status == ProductStatus.Published && IsInStock();
    }

    public void IncreaseStock(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive", nameof(amount));

        StockQuantity += amount;
        LastStockUpdate = DateTime.UtcNow;
        SetUpdatedAt();
        
        ProductStockUpdatedEvent();
    }

    public void DecreaseStock(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive", nameof(amount));

        if (StockQuantity < amount)
            throw new InvalidOperationException("Insufficient stock to decrease");

        StockQuantity -= amount;
        LastStockUpdate = DateTime.UtcNow;
        SetUpdatedAt();
        
        ProductStockUpdatedEvent();
    }

    public void ProductCreatedEvent()
    {
        AddDomainEvent(new ProductCreatedEvent(Id, Name, SKU, CategoryId, BrandId, Price, StockQuantity));
    }

    public void ProductUpdatedEvent()
    {
        AddDomainEvent(new ProductUpdatedEvent(Id, Name, SKU, CategoryId, BrandId, Price, StockQuantity));
    }

    public void ProductStockUpdatedEvent()
    {
        AddDomainEvent(new ProductStockUpdatedEvent(Id, SKU, StockQuantity, LastStockUpdate!.Value));
    }
}

public enum ProductStatus
{
    Draft,
    Published,
    Discontinued,
    OutOfStock
}

public class ProductDimensions
{
    public decimal Length { get; private set; }
    public decimal Width { get; private set; }
    public decimal Height { get; private set; }

    public ProductDimensions(decimal length, decimal width, decimal height)
    {
        Length = length;
        Width = width;
        Height = height;
    }

    public decimal GetVolume()
    {
        return Length * Width * Height;
    }
}