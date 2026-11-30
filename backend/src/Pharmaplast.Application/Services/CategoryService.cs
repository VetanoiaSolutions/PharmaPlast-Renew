using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Pharmaplast.Application.DTOs.Category;
using Pharmaplast.Application.Helpers;
using Pharmaplast.Application.IServices;
using Pharmaplast.Application.Responses;
using Pharmaplast.Domain.IRepository;
using Pharmaplast.Domain.IStorage;

namespace Pharmaplast.Application.Services
{
    /// <summary>Admin category CRUD. Rules: unique slug, parent must exist and must not create a loop.</summary>
    public class CategoryService(
        IUnitOfWork unitOfWork,
        IFileStorage storage,
        IValidator<AddCategoryDto> addValidator,
        IValidator<EditCategoryDto> editValidator) : ICategoryService
    {
        public async Task<ServiceResult<int>> AddCategory(AddCategoryDto dto, string? userId)
        {
            var validation = await addValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return ServiceResult<int>.Fail(validation.Errors.Select(e => e.ErrorMessage));

            var refs = await CheckReferences(dto, null);
            if (refs != null) return ServiceResult<int>.Fail(refs);

            var slug = await ResolveSlug(dto.Slug, dto.Name, null);
            if (slug == null) return ServiceResult<int>.Fail("This slug is already used by another category");

            var entity = AddCategoryDto.ToEntity(dto, slug, userId);
            await unitOfWork.Categories.AddAsync(entity);
            await unitOfWork.CompleteAsync();
            return ServiceResult<int>.Success(entity.Id);
        }

        public async Task<ServiceResult<int>> EditCategory(EditCategoryDto dto, string? userId)
        {
            var validation = await editValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return ServiceResult<int>.Fail(validation.Errors.Select(e => e.ErrorMessage));

            var entity = await unitOfWork.Categories.GetByIdAsync(dto.Id);
            if (entity == null)
                return ServiceResult<int>.Fail("Category not found");

            var refs = await CheckReferences(dto, dto.Id);
            if (refs != null) return ServiceResult<int>.Fail(refs);

            var slug = await ResolveSlug(dto.Slug, dto.Name, dto.Id);
            if (slug == null) return ServiceResult<int>.Fail("This slug is already used by another category");

            entity.Name = dto.Name.Trim();
            entity.ArName = dto.ArName?.Trim();
            entity.Slug = slug;
            entity.Description = dto.Description;
            entity.ArDescription = dto.ArDescription;
            entity.ParentId = dto.ParentId;
            entity.ImageId = dto.ImageId;
            entity.IconId = dto.IconId;
            entity.SortOrder = dto.SortOrder;
            entity.IsActive = dto.IsActive;
            entity.ModifiedBy = userId;
            entity.ModifiedDate = DateTime.UtcNow;

            await unitOfWork.CompleteAsync();
            return ServiceResult<int>.Success(entity.Id);
        }

        public async Task<ServiceResult<GetCategoryDto>> GetCategoryById(int id)
        {
            var entity = await unitOfWork.Categories.FindAsync(c => c.Id == id, new[] { "Image", "Icon" });
            if (entity == null)
                return ServiceResult<GetCategoryDto>.Fail("Category not found");

            var count = await unitOfWork.ProductCategories.CountAsync(pc => pc.CategoryId == id);
            return ServiceResult<GetCategoryDto>.Success(GetCategoryDto.FromEntity(entity, ImageUrl(entity.Image?.ThumbPath ?? entity.Image?.StoragePath), ImageUrl(entity.Icon?.StoragePath), count));
        }

        public async Task<ServiceResult<List<GetCategoryDto>>> GetAllCategories()
        {
            var entities = (await unitOfWork.Categories.FindAllAsync(c => true, new[] { "Image", "Icon" }))
                .OrderBy(c => c.SortOrder).ThenBy(c => c.Name).ToList();
            var counts = await unitOfWork.ProductCategories.GetAsQueryable()
                .GroupBy(pc => pc.CategoryId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

            return ServiceResult<List<GetCategoryDto>>.Success(entities
                .Select(c => GetCategoryDto.FromEntity(c, ImageUrl(c.Image?.ThumbPath ?? c.Image?.StoragePath), ImageUrl(c.Icon?.StoragePath), counts.GetValueOrDefault(c.Id)))
                .ToList());
        }

        public async Task<ServiceResult<bool>> DeleteCategory(int id)
        {
            var entity = await unitOfWork.Categories.GetByIdAsync(id);
            if (entity == null)
                return ServiceResult<bool>.Fail("Category not found");

            if (await unitOfWork.Categories.AnyAsync(c => c.ParentId == id))
                return ServiceResult<bool>.Fail("Category has sub-categories. Move or delete them first");

            if (await unitOfWork.ProductCategories.AnyAsync(pc => pc.CategoryId == id))
                return ServiceResult<bool>.Fail("Category has products and cannot be deleted. Hide it instead (untick Active)");

            unitOfWork.Categories.Delete(entity);
            await unitOfWork.CompleteAsync();
            return ServiceResult<bool>.Success(true);
        }

        // ── helpers ────────────────────────────────────────────────────────────────
        private string? ImageUrl(string? path) => path == null ? null : storage.GetPublicUrl(path);

        /// <summary>Returns an error message, or null when parent/image are fine.</summary>
        private async Task<string?> CheckReferences(AddCategoryDto dto, int? selfId)
        {
            if (dto.ImageId != null && !await unitOfWork.MediaFiles.AnyAsync(m => m.Id == dto.ImageId))
                return "Image not found";
            if (dto.IconId != null && !await unitOfWork.MediaFiles.AnyAsync(m => m.Id == dto.IconId))
                return "Icon not found";

            if (dto.ParentId == null) return null;
            if (dto.ParentId == selfId) return "A category cannot be its own parent";
            if (!await unitOfWork.Categories.AnyAsync(c => c.Id == dto.ParentId))
                return "Parent category not found";

            if (selfId != null)
            {
                // Walk up from the new parent: reaching selfId means the move would create a loop.
                var parents = await unitOfWork.Categories.GetAsQueryable().Select(c => new { c.Id, c.ParentId }).ToDictionaryAsync(c => c.Id, c => c.ParentId);
                for (int? current = dto.ParentId, guard = 0; current != null && guard < 50; current = parents.GetValueOrDefault(current.Value), guard++)
                    if (current == selfId) return "A category cannot be moved inside one of its own sub-categories";
            }
            return null;
        }

        /// <summary>Explicit slug must be free (null = taken). Generated slug gets "-2", "-3"... until free.</summary>
        private async Task<string?> ResolveSlug(string? requested, string name, int? selfId)
        {
            if (!string.IsNullOrWhiteSpace(requested))
            {
                var slug = requested.Trim().ToLowerInvariant();
                return await unitOfWork.Categories.AnyAsync(c => c.Slug == slug && c.Id != selfId) ? null : slug;
            }

            var baseSlug = SlugHelper.ToSlug(name);
            var candidate = baseSlug;
            for (var i = 2; await unitOfWork.Categories.AnyAsync(c => c.Slug == candidate && c.Id != selfId); i++)
                candidate = $"{baseSlug}-{i}";
            return candidate;
        }
    }
}
