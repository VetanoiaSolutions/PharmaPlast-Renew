using Pharmaplast.Application.DTOs.Product;
using Pharmaplast.Application.Responses;

namespace Pharmaplast.Application.IServices
{
    /// <summary>Admin product management.</summary>
    public interface IProductService
    {
        Task<ServiceResult<int>> AddProduct(AddProductDto dto, string? userId);
        Task<ServiceResult<int>> EditProduct(EditProductDto dto, string? userId);
        Task<ServiceResult<AdminProductDto>> GetProductById(int id);
        Task<ServiceResultWithHeader<List<AdminProductListItemDto>>> GetProducts(AdminProductFilterDto filter);
        Task<ServiceResult<bool>> DeleteProduct(int id);
    }
}
