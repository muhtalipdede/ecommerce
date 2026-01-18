using Products.Domain.Entities;

namespace Products.Application.DTOs.Responses;

public class DiscountedProductResponse
{
    public required string Id { get; set; } = string.Empty;
    public required string Name { get; set; } = string.Empty;
    public required string Description { get; set; } = string.Empty;
    public required decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public required List<string> Images { get; set; } = new();
    public required Category Category { get; set; }
    public required Brand Brand { get; set; }
    public required int Stock { get; set; }
    public required double Rating { get; set; }
    public required int ReviewCount { get; set; }
    public bool? IsNew { get; set; }
    public bool? IsFeatured { get; set; }
    public double? Discount { get; set; }
    public Dictionary<string, List<string>>? Variants { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}