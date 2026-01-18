using Products.Application.DTOs.Responses;
using Products.Application.Services.Interfaces;

namespace Products.Application.Services;

public class ProductService : IProductService
{
    public Task<IEnumerable<FeaturedProductResponse>> GetFeaturedProductsAsync(int limit)
    {
        var list = new List<FeaturedProductResponse>();
        for (int i = 0; i < limit; i++)
        {
            var featuredProduct = new FeaturedProductResponse()
            {
                Id = Guid.NewGuid().ToString(),
                Name = $"Featured Product {i + 1}",
                Description = "This is a featured product.",
                Price = 99.99m,
                Images = new List<string> { "image1.jpg", "image2.jpg" },
                Category = new Domain.Entities.Category("CategoryName", "category-slug"),
                Brand = new Domain.Entities.Brand("BrandName"),
                Stock = 50,
                Rating = 4.5,
                ReviewCount = 120,
                IsFeatured = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            list.Add(featuredProduct);
        }
        return Task.FromResult<IEnumerable<FeaturedProductResponse>>(list);
    }

    public Task<IEnumerable<DiscountedProductResponse>> GetDiscountedProductsAsync(int limit)
    {
        var list = new List<DiscountedProductResponse>();
        for (int i = 0; i < limit; i++)
        {
            var discountedProduct = new DiscountedProductResponse()
            {
                Id = Guid.NewGuid().ToString(),
                Name = $"Discounted Product {i + 1}",
                Description = "This is a discounted product.",
                Price = 99.99m,
                Images = new List<string> { "image1.jpg", "image2.jpg" },
                Category = new Domain.Entities.Category("CategoryName", "category-slug"),
                Brand = new Domain.Entities.Brand("BrandName"),
                Stock = 50,
                Rating = 4.5,
                ReviewCount = 120,
                IsFeatured = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            list.Add(discountedProduct);
        }
        return Task.FromResult<IEnumerable<DiscountedProductResponse>>(list);
    }
    public Task<IEnumerable<NewProductResponse>> GetNewProductsAsync(int limit)
    {
        var list = new List<NewProductResponse>();
        for (int i = 0; i < limit; i++)
        {
            var newProduct = new NewProductResponse()
            {
                Id = Guid.NewGuid().ToString(),
                Name = $"New Product {i + 1}",
                Description = "This is a new product.",
                Price = 99.99m,
                Images = new List<string> { "image1.jpg", "image2.jpg" },
                Category = new Domain.Entities.Category("CategoryName", "category-slug"),
                Brand = new Domain.Entities.Brand("BrandName"),
                Stock = 50,
                Rating = 4.5,
                ReviewCount = 120,
                IsFeatured = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            list.Add(newProduct);
        }
        return Task.FromResult<IEnumerable<NewProductResponse>>(list);
    }

    public Task<ProductDetailResponse> GetProductByIdAsync(Guid id)
    {
        var product = new ProductDetailResponse()
        {
            Id = id.ToString(),
            Name = "Sample Product",
            Description = "This is a sample product description.",
            Price = 199.99m,
            OriginalPrice = 249.99m,
            Images = new List<string> { "image1.jpg", "image2.jpg" },
            Category = new Domain.Entities.Category("CategoryName", "category-slug"),
            Brand = new Domain.Entities.Brand("BrandName"),
            Stock = 100,
            Rating = 4.7,
            ReviewCount = 250,
            IsNew = true,
            IsFeatured = true,
            Discount = 20.0,
            Variants = new Dictionary<string, List<string>>
            {
                { "Color", new List<string> { "Red", "Blue", "Green" } },
                { "Size", new List<string> { "S", "M", "L", "XL" } }
            },
            CreatedAt = DateTime.UtcNow.AddMonths(-1),
            UpdatedAt = DateTime.UtcNow
        };
        return Task.FromResult(product);
    }
}