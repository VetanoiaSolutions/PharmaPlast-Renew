using Pharmaplast.Application.DTOs.Content;
using Pharmaplast.Application.Responses;

namespace Pharmaplast.Application.IServices
{
    /// <summary>Editable page sections. Public reads return only active items.</summary>
    public interface IContentService
    {
        /// <summary>All active items of every section of a page ("home" -> "home.hero", "home.stats"...), keyed by section.</summary>
        Task<ServiceResult<Dictionary<string, List<ContentItemDto>>>> GetPage(string page, string? lang = null);

        Task<ServiceResult<List<AdminContentItemDto>>> GetSectionItems(string section);
        Task<ServiceResult<Dictionary<string, int>>> GetSectionCounts();
        Task<ServiceResult<int>> AddItem(AddContentItemDto dto, string? userId);
        Task<ServiceResult<int>> EditItem(EditContentItemDto dto, string? userId);
        Task<ServiceResult<bool>> DeleteItem(int id);
        Task<ServiceResult<bool>> Reorder(ReorderContentDto dto, string? userId);
    }
}
