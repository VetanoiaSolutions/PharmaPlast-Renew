using Pharmaplast.Application.DTOs.Category;
using Pharmaplast.Application.Responses;

namespace Pharmaplast.Application.IServices
{
    /// <summary>Admin category management.</summary>
    public interface ICategoryService
    {
        Task<ServiceResult<int>> AddCategory(AddCategoryDto dto, string? userId);
        Task<ServiceResult<int>> EditCategory(EditCategoryDto dto, string? userId);
        Task<ServiceResult<GetCategoryDto>> GetCategoryById(int id);
        Task<ServiceResult<List<GetCategoryDto>>> GetAllCategories();
        Task<ServiceResult<bool>> DeleteCategory(int id);
    }
}
