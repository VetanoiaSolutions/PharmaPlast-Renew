using Pharmaplast.Application.DTOs.Content;
using Pharmaplast.Application.Responses;

namespace Pharmaplast.Application.IServices
{
    /// <summary>Blog articles and events.</summary>
    public interface IPostService
    {
        Task<ServiceResultWithHeader<List<PostCardDto>>> GetPublishedPosts(PublicPostFilterDto filter);
        Task<ServiceResult<PostDetailDto>> GetPublishedPostBySlug(string slug);

        Task<ServiceResultWithHeader<List<AdminPostDto>>> GetPosts(AdminPostFilterDto filter);
        Task<ServiceResult<AdminPostDto>> GetPostById(int id);
        Task<ServiceResult<int>> AddPost(AddPostDto dto, string? userId);
        Task<ServiceResult<int>> EditPost(EditPostDto dto, string? userId);
        Task<ServiceResult<bool>> DeletePost(int id);
    }
}
