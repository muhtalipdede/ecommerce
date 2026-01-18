using Products.Application.DTOs.Responses;

namespace Products.Application.Services.Interfaces;

public interface IProductService
{
    Task<IEnumerable<FeaturedProductResponse>> GetFeaturedProductsAsync(int limit);
    Task<IEnumerable<DiscountedProductResponse>> GetDiscountedProductsAsync(int limit);
    Task<IEnumerable<NewProductResponse>> GetNewProductsAsync(int limit);
    Task<ProductDetailResponse> GetProductByIdAsync(Guid id);
}