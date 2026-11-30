using Pharmaplast.Application.DTOs.Media;
using Pharmaplast.Application.Responses;

namespace Pharmaplast.Application.IServices
{
    public interface IMediaService
    {
        Task<ServiceResult<MediaDto>> UploadImage(Stream content, string fileName, long length, string? userId, CancellationToken ct = default);
        Task<ServiceResult<int>> EditMedia(EditMediaDto dto, string? userId);
        Task<ServiceResultWithHeader<List<MediaDto>>> GetMedia(MediaFilterDto filter);
        Task<ServiceResult<bool>> DeleteMedia(int id);
    }
}
