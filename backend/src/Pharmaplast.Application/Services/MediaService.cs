using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Pharmaplast.Application.DTOs.Media;
using Pharmaplast.Application.Helpers;
using Pharmaplast.Application.IServices;
using Pharmaplast.Application.Responses;
using Pharmaplast.Domain.Entities.MediaEntities;
using Pharmaplast.Domain.Helper;
using Pharmaplast.Domain.IRepository;
using Pharmaplast.Domain.IStorage;
using Pharmaplast.Domain.Setting;

namespace Pharmaplast.Application.Services
{
    /// <summary>
    /// Media library. Uploads are checked by their CONTENT (magic bytes), stored under a new random name
    /// ("yyyy/MM/name-1a2b3c4d.png"), and can only be deleted when nothing uses them.
    /// </summary>
    public class MediaService(
        IUnitOfWork unitOfWork,
        IFileStorage storage,
        IOptions<StorageSettings> settings,
        IValidator<EditMediaDto> editValidator) : IMediaService
    {
        public async Task<ServiceResult<MediaDto>> UploadImage(Stream content, string fileName, long length, string? userId, CancellationToken ct = default)
        {
            var max = settings.Value.MaxUploadBytes;
            if (length <= 0)
                return ServiceResult<MediaDto>.Fail("The file is empty");
            if (length > max)
                return ServiceResult<MediaDto>.Fail($"The file is larger than {max / (1024 * 1024)} MB");

            using var buffer = new MemoryStream();
            await content.CopyToAsync(buffer, ct);
            if (buffer.Length > max)
                return ServiceResult<MediaDto>.Fail($"The file is larger than {max / (1024 * 1024)} MB");

            var info = ImageInspector.Inspect(buffer.ToArray());
            if (info == null)
                return ServiceResult<MediaDto>.Fail("Only JPG, PNG, GIF or WebP images are allowed");

            var now = DateTime.UtcNow;
            var baseName = SlugHelper.ToSlug(Path.GetFileNameWithoutExtension(fileName));
            if (baseName.Length > 80) baseName = baseName[..80].Trim('-');
            var relativePath = $"{now:yyyy}/{now:MM}/{baseName}-{Guid.NewGuid().ToString("N")[..8]}{info.Extension}";

            buffer.Position = 0;
            await storage.SaveAsync(buffer, relativePath, ct);

            var entity = new MediaFile
            {
                FileName = Path.GetFileName(fileName).Length > 255 ? Path.GetFileName(fileName)[..255] : Path.GetFileName(fileName),
                StoragePath = relativePath,
                ContentType = info.ContentType,
                SizeBytes = buffer.Length,
                Width = info.Width,
                Height = info.Height,
                CreatedBy = userId,
                CreationDate = now
            };
            await unitOfWork.MediaFiles.AddAsync(entity);
            await unitOfWork.CompleteAsync();
            return ServiceResult<MediaDto>.Success(MediaDto.FromEntity(entity, storage.GetPublicUrl));
        }

        public async Task<ServiceResult<int>> EditMedia(EditMediaDto dto, string? userId)
        {
            var validation = await editValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return ServiceResult<int>.Fail(validation.Errors.Select(e => e.ErrorMessage));

            var entity = await unitOfWork.MediaFiles.GetByIdAsync(dto.Id);
            if (entity == null)
                return ServiceResult<int>.Fail("Image not found");

            entity.AltText = string.IsNullOrWhiteSpace(dto.AltText) ? null : dto.AltText.Trim();
            entity.ArAltText = string.IsNullOrWhiteSpace(dto.ArAltText) ? null : dto.ArAltText.Trim();
            entity.ModifiedBy = userId;
            entity.ModifiedDate = DateTime.UtcNow;
            await unitOfWork.CompleteAsync();
            return ServiceResult<int>.Success(entity.Id);
        }

        public async Task<ServiceResultWithHeader<List<MediaDto>>> GetMedia(MediaFilterDto filter)
        {
            var query = unitOfWork.MediaFiles.FindAllQueryable(m => true).AsNoTracking();
            var search = filter.Search?.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(m => m.FileName.ToLower().Contains(search) || (m.AltText != null && m.AltText.ToLower().Contains(search)));

            var page = await PagedList<MediaFile>.CreateAsync(query.OrderByDescending(m => m.Id), filter.PageNumber, Math.Clamp(filter.PageSize, 1, 100));
            var dtos = page.Select(m => MediaDto.FromEntity(m, storage.GetPublicUrl)).ToList();
            return PagedResult.From(new PagedList<MediaDto>(dtos, page.CurrentPage, page.TotalCount, page.PageSize, page.StartFrom, page.EndTo));
        }

        public async Task<ServiceResult<bool>> DeleteMedia(int id)
        {
            var entity = await unitOfWork.MediaFiles.GetByIdAsync(id);
            if (entity == null)
                return ServiceResult<bool>.Fail("Image not found");

            if (await unitOfWork.Products.AnyAsync(p => p.MainImageId == id)
                || await unitOfWork.ProductImages.AnyAsync(i => i.MediaFileId == id)
                || await unitOfWork.Categories.AnyAsync(c => c.ImageId == id || c.IconId == id)
                || await unitOfWork.ContentItems.AnyAsync(c => c.ImageId == id)
                || await unitOfWork.Posts.AnyAsync(p => p.ImageId == id))
                return ServiceResult<bool>.Fail("This image is used by a product, category, page section or post. Remove it there first");

            unitOfWork.MediaFiles.Delete(entity);
            await unitOfWork.CompleteAsync();

            // Files go after the row: a failed file delete leaves an orphan file, never a broken image.
            await storage.DeleteAsync(entity.StoragePath);
            if (entity.ThumbPath != null) await storage.DeleteAsync(entity.ThumbPath);
            return ServiceResult<bool>.Success(true);
        }
    }
}
