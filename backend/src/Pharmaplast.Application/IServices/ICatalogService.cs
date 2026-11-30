using Pharmaplast.Application.DTOs.Catalog;
using Pharmaplast.Application.Responses;

namespace Pharmaplast.Application.IServices
{
    /// <summary>Read-only catalogue for the PUBLIC site. Returns only active products in visible categories.</summary>
    public interface ICatalogService
    {
        Task<ServiceResult<List<CategoryNodeDto>>> GetCategoryTree(string? lang = null);
        Task<ServiceResult<CategoryPageDto>> GetCategoryBySlug(string slug, string? lang = null);
        Task<ServiceResultWithHeader<List<ProductCardDto>>> GetProducts(CatalogProductFilterDto filter);
        Task<ServiceResult<ProductDetailDto>> GetProductBySlug(string slug);
    }
}
