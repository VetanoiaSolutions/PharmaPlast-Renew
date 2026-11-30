using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Pharmaplast.Application.DTOs.Content;
using Pharmaplast.Application.DTOs.Media;
using Pharmaplast.Application.Helpers;
using Pharmaplast.Application.IServices;
using Pharmaplast.Domain.Constants;
using Pharmaplast.Application.Responses;
using Pharmaplast.Domain.Entities.ContentEntities;
using Pharmaplast.Domain.IRepository;
using Pharmaplast.Domain.IStorage;

namespace Pharmaplast.Application.Services
{
    public class ContentService(
        IUnitOfWork unitOfWork,
        IFileStorage storage,
        IValidator<AddContentItemDto> addValidator,
        IValidator<EditContentItemDto> editValidator) : IContentService
    {
        public async Task<ServiceResult<Dictionary<string, List<ContentItemDto>>>> GetPage(string page, string? lang = null)
        {
            var prefix = (page ?? "").Trim().ToLowerInvariant() + ".";
            var items = await unitOfWork.ContentItems
                .FindAllQueryable(i => i.IsActive && i.Section.StartsWith(prefix), new[] { nameof(ContentItem.Image) })
                .AsNoTracking()
                .OrderBy(i => i.Section).ThenBy(i => i.SortOrder).ThenBy(i => i.Id)
                .ToListAsync();

            // Overlay languages (fr, de...): translated text fields, English where a field has no translation.
            var overlay = await TranslationOverlay.LoadAsync(unitOfWork, lang, TranslatableTypes.ContentItem, items.Select(i => i.Id).ToList());
            ContentItemDto Localize(ContentItem i)
            {
                var dto = ContentItemDto.FromEntity(i, storage.GetPublicUrl);
                dto.Title = overlay.Get(i.Id, TranslatableFields.Title, dto.Title);
                dto.Subtitle = overlay.Get(i.Id, TranslatableFields.Subtitle, dto.Subtitle);
                dto.Body = overlay.Get(i.Id, TranslatableFields.Body, dto.Body);
                dto.LinkText = overlay.Get(i.Id, TranslatableFields.LinkText, dto.LinkText);
                return dto;
            }

            return ServiceResult<Dictionary<string, List<ContentItemDto>>>.Success(items
                .GroupBy(i => i.Section)
                .ToDictionary(g => g.Key, g => g.Select(Localize).ToList()));
        }

        public async Task<ServiceResult<List<AdminContentItemDto>>> GetSectionItems(string section)
        {
            var items = await unitOfWork.ContentItems
                .FindAllQueryable(i => i.Section == section, new[] { nameof(ContentItem.Image) })
                .AsNoTracking()
                .OrderBy(i => i.SortOrder).ThenBy(i => i.Id)
                .ToListAsync();
            return ServiceResult<List<AdminContentItemDto>>.Success(items.Select(ToAdmin).ToList());
        }

        public async Task<ServiceResult<Dictionary<string, int>>> GetSectionCounts()
            => ServiceResult<Dictionary<string, int>>.Success(await unitOfWork.ContentItems.GetAsQueryable()
                .GroupBy(i => i.Section).Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count));

        public async Task<ServiceResult<int>> AddItem(AddContentItemDto dto, string? userId)
        {
            var validation = await addValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return ServiceResult<int>.Fail(validation.Errors.Select(e => e.ErrorMessage));
            if (dto.ImageId != null && !await unitOfWork.MediaFiles.AnyAsync(m => m.Id == dto.ImageId))
                return ServiceResult<int>.Fail("Image not found");

            var section = dto.Section.Trim();
            var last = await unitOfWork.ContentItems.FindAllQueryable(i => i.Section == section)
                .Select(i => (int?)i.SortOrder).MaxAsync() ?? -1;

            var entity = new ContentItem { Section = section, SortOrder = last + 1, CreatedBy = userId, CreationDate = DateTime.UtcNow };
            Apply(entity, dto);
            await unitOfWork.ContentItems.AddAsync(entity);
            await unitOfWork.CompleteAsync();
            return ServiceResult<int>.Success(entity.Id);
        }

        public async Task<ServiceResult<int>> EditItem(EditContentItemDto dto, string? userId)
        {
            var validation = await editValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return ServiceResult<int>.Fail(validation.Errors.Select(e => e.ErrorMessage));

            var entity = await unitOfWork.ContentItems.GetByIdAsync(dto.Id);
            if (entity == null)
                return ServiceResult<int>.Fail("Content item not found");
            if (dto.ImageId != null && !await unitOfWork.MediaFiles.AnyAsync(m => m.Id == dto.ImageId))
                return ServiceResult<int>.Fail("Image not found");

            Apply(entity, dto);   // the section of an existing item never changes
            entity.ModifiedBy = userId;
            entity.ModifiedDate = DateTime.UtcNow;
            await unitOfWork.CompleteAsync();
            return ServiceResult<int>.Success(entity.Id);
        }

        public async Task<ServiceResult<bool>> DeleteItem(int id)
        {
            var entity = await unitOfWork.ContentItems.GetByIdAsync(id);
            if (entity == null)
                return ServiceResult<bool>.Fail("Content item not found");
            unitOfWork.ContentItems.Delete(entity);
            await unitOfWork.CompleteAsync();
            return ServiceResult<bool>.Success(true);
        }

        public async Task<ServiceResult<bool>> Reorder(ReorderContentDto dto, string? userId)
        {
            var items = (await unitOfWork.ContentItems.FindAllAsync(i => i.Section == dto.Section)).ToList();
            if (items.Count != dto.Ids.Distinct().Count() || items.Any(i => !dto.Ids.Contains(i.Id)))
                return ServiceResult<bool>.Fail("The list does not match the items of this section. Reload the page and try again");

            for (var n = 0; n < dto.Ids.Count; n++)
            {
                var item = items.First(i => i.Id == dto.Ids[n]);
                if (item.SortOrder == n) continue;
                item.SortOrder = n;
                item.ModifiedBy = userId;
                item.ModifiedDate = DateTime.UtcNow;
            }
            await unitOfWork.CompleteAsync();
            return ServiceResult<bool>.Success(true);
        }

        // ── helpers ────────────────────────────────────────────────────────────────
        private static string? Clean(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();

        private static void Apply(ContentItem e, AddContentItemDto d)
        {
            e.Title = Clean(d.Title); e.ArTitle = Clean(d.ArTitle);
            e.Subtitle = Clean(d.Subtitle); e.ArSubtitle = Clean(d.ArSubtitle);
            e.Body = Clean(d.Body); e.ArBody = Clean(d.ArBody);
            e.ImageId = d.ImageId;
            e.VideoUrl = Clean(d.VideoUrl);
            e.LinkUrl = Clean(d.LinkUrl); e.LinkText = Clean(d.LinkText); e.ArLinkText = Clean(d.ArLinkText);
            e.IsActive = d.IsActive;
        }

        private AdminContentItemDto ToAdmin(ContentItem e)
        {
            var pub = ContentItemDto.FromEntity(e, storage.GetPublicUrl);
            return new AdminContentItemDto
            {
                Id = pub.Id, Title = pub.Title, ArTitle = pub.ArTitle, Subtitle = pub.Subtitle, ArSubtitle = pub.ArSubtitle,
                Body = pub.Body, ArBody = pub.ArBody, ImageUrl = pub.ImageUrl, ThumbUrl = pub.ThumbUrl, VideoUrl = pub.VideoUrl,
                LinkUrl = pub.LinkUrl, LinkText = pub.LinkText, ArLinkText = pub.ArLinkText,
                Section = e.Section, ImageId = e.ImageId, Image = e.Image == null ? null : MediaDto.FromEntity(e.Image, storage.GetPublicUrl),
                SortOrder = e.SortOrder, IsActive = e.IsActive, ModifiedDate = e.ModifiedDate ?? e.CreationDate
            };
        }
    }
}
