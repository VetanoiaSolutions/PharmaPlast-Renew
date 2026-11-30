using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Pharmaplast.Application.DTOs.Media;
using Pharmaplast.Application.DTOs.Product;
using Pharmaplast.Application.Helpers;
using Pharmaplast.Application.IServices;
using Pharmaplast.Application.Responses;
using Pharmaplast.Domain.Entities.CatalogEntities;
using Pharmaplast.Domain.Helper;
using Pharmaplast.Domain.IRepository;
using Pharmaplast.Domain.IStorage;

namespace Pharmaplast.Application.Services
{
    /// <summary>
    /// Admin product CRUD. A save sends the WHOLE product (fields + categories + gallery + sections);
    /// the service applies the difference to what is stored.
    /// </summary>
    public class ProductService(
        IUnitOfWork unitOfWork,
        IFileStorage storage,
        IValidator<AddProductDto> addValidator,
        IValidator<EditProductDto> editValidator) : IProductService
    {
        private const int MaxPageSize = 100;

        public async Task<ServiceResult<int>> AddProduct(AddProductDto dto, string? userId)
        {
            var validation = await addValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return ServiceResult<int>.Fail(validation.Errors.Select(e => e.ErrorMessage));

            var refs = await CheckReferences(dto);
            if (refs != null) return ServiceResult<int>.Fail(refs);

            var slug = await ResolveSlug(dto.Slug, dto.Name, null);
            if (slug == null) return ServiceResult<int>.Fail("This slug is already used by another product");

            var entity = new Product { Slug = slug, CreatedBy = userId, CreationDate = DateTime.UtcNow };
            Apply(entity, dto, userId);
            await unitOfWork.Products.AddAsync(entity);
            await unitOfWork.CompleteAsync();
            return ServiceResult<int>.Success(entity.Id);
        }

        public async Task<ServiceResult<int>> EditProduct(EditProductDto dto, string? userId)
        {
            var validation = await editValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return ServiceResult<int>.Fail(validation.Errors.Select(e => e.ErrorMessage));

            var entity = await unitOfWork.Products.FindAsync(p => p.Id == dto.Id,
                new[] { nameof(Product.ProductCategories), nameof(Product.Images), nameof(Product.InfoSections) });
            if (entity == null)
                return ServiceResult<int>.Fail("Product not found");

            var refs = await CheckReferences(dto);
            if (refs != null) return ServiceResult<int>.Fail(refs);

            var slug = await ResolveSlug(dto.Slug, dto.Name, dto.Id);
            if (slug == null) return ServiceResult<int>.Fail("This slug is already used by another product");

            entity.Slug = slug;
            entity.ModifiedBy = userId;
            entity.ModifiedDate = DateTime.UtcNow;
            Apply(entity, dto, userId);
            await unitOfWork.CompleteAsync();
            return ServiceResult<int>.Success(entity.Id);
        }

        public async Task<ServiceResult<AdminProductDto>> GetProductById(int id)
        {
            var p = await unitOfWork.Products.FindAllQueryable(x => x.Id == id).AsNoTracking()
                .Include(x => x.MainImage)
                .Include(x => x.Images).ThenInclude(i => i.MediaFile)
                .Include(x => x.InfoSections)
                .Include(x => x.ProductCategories)
                .FirstOrDefaultAsync();
            if (p == null)
                return ServiceResult<AdminProductDto>.Fail("Product not found");

            return ServiceResult<AdminProductDto>.Success(new AdminProductDto
            {
                Id = p.Id,
                Name = p.Name,
                ArName = p.ArName,
                Slug = p.Slug,
                Sku = p.Sku,
                ShortDescription = p.ShortDescription,
                ArShortDescription = p.ArShortDescription,
                IsNew = p.IsNew,
                SortOrder = p.SortOrder,
                IsActive = p.IsActive,
                CategoryIds = p.ProductCategories.Select(pc => pc.CategoryId).ToList(),
                MainImage = p.MainImage == null ? null : MediaDto.FromEntity(p.MainImage, storage.GetPublicUrl),
                Gallery = p.Images.Where(i => i.MediaFile != null).OrderBy(i => i.SortOrder)
                    .Select(i => MediaDto.FromEntity(i.MediaFile!, storage.GetPublicUrl)).ToList(),
                Sections = p.InfoSections.OrderBy(s => s.SortOrder).Select(s => new AdminInfoSectionDto
                {
                    Id = s.Id, Key = s.Key, Title = s.Title, ArTitle = s.ArTitle, Content = s.Content, ArContent = s.ArContent
                }).ToList(),
                CreationDate = p.CreationDate,
                ModifiedDate = p.ModifiedDate
            });
        }

        public async Task<ServiceResultWithHeader<List<AdminProductListItemDto>>> GetProducts(AdminProductFilterDto filter)
        {
            var query = unitOfWork.Products.FindAllQueryable(p => true).AsNoTracking();

            var search = filter.Search?.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                var lower = search.ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(lower) || p.Slug.Contains(lower)
                                         || (p.Sku != null && p.Sku.ToLower().Contains(lower))
                                         || (p.ArName != null && p.ArName.Contains(search)));
            }
            if (filter.CategoryId != null)
                query = query.Where(p => p.ProductCategories.Any(pc => pc.CategoryId == filter.CategoryId));
            if (filter.IsActive != null)
                query = query.Where(p => p.IsActive == filter.IsActive);

            var page = await PagedList<AdminProductListItemDto>.CreateAsync(
                query.OrderBy(p => p.Name).Select(p => new AdminProductListItemDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    ArName = p.ArName,
                    Slug = p.Slug,
                    Sku = p.Sku,
                    IsActive = p.IsActive,
                    IsNew = p.IsNew,
                    ImageUrl = p.MainImage == null ? null : (p.MainImage.ThumbPath ?? p.MainImage.StoragePath),
                    CategoryNames = p.ProductCategories.Select(pc => pc.Category!.Name).ToList(),
                    ModifiedDate = p.ModifiedDate ?? p.CreationDate
                }),
                filter.PageNumber, Math.Clamp(filter.PageSize, 1, MaxPageSize));

            foreach (var row in page)
                row.ImageUrl = row.ImageUrl == null ? null : storage.GetPublicUrl(row.ImageUrl);
            return PagedResult.From(page);
        }

        public async Task<ServiceResult<bool>> DeleteProduct(int id)
        {
            var entity = await unitOfWork.Products.GetByIdAsync(id);
            if (entity == null)
                return ServiceResult<bool>.Fail("Product not found");

            // Category links, gallery rows and sections are deleted with it (cascade).
            // Quote requests keep the product name they were sent with. Image files stay in the media library.
            unitOfWork.Products.Delete(entity);
            await unitOfWork.CompleteAsync();
            return ServiceResult<bool>.Success(true);
        }

        // ── helpers ────────────────────────────────────────────────────────────────

        /// <summary>Copies the DTO onto the (tracked) entity, applying differences to the child collections.</summary>
        private static void Apply(Product entity, AddProductDto dto, string? userId)
        {
            entity.Name = dto.Name.Trim();
            entity.ArName = Clean(dto.ArName);
            entity.Sku = Clean(dto.Sku);
            entity.ShortDescription = Clean(dto.ShortDescription);
            entity.ArShortDescription = Clean(dto.ArShortDescription);
            entity.IsNew = dto.IsNew;
            entity.SortOrder = dto.SortOrder;
            entity.IsActive = dto.IsActive;
            entity.MainImageId = dto.MainImageId;

            // Categories
            var wanted = dto.CategoryIds.Distinct().ToHashSet();
            foreach (var link in entity.ProductCategories.Where(pc => !wanted.Contains(pc.CategoryId)).ToList())
                entity.ProductCategories.Remove(link);
            foreach (var categoryId in wanted.Except(entity.ProductCategories.Select(pc => pc.CategoryId)))
                entity.ProductCategories.Add(new ProductCategory { CategoryId = categoryId });

            // Gallery (order = list order; duplicates and the main image are skipped)
            var gallery = dto.GalleryImageIds.Distinct().Where(id => id != dto.MainImageId).ToList();
            foreach (var image in entity.Images.Where(i => !gallery.Contains(i.MediaFileId)).ToList())
                entity.Images.Remove(image);
            for (var i = 0; i < gallery.Count; i++)
            {
                var existing = entity.Images.FirstOrDefault(x => x.MediaFileId == gallery[i]);
                if (existing != null) existing.SortOrder = i;
                else entity.Images.Add(new ProductImage { MediaFileId = gallery[i], SortOrder = i, CreatedBy = userId, CreationDate = DateTime.UtcNow });
            }

            // Info sections, matched by Key
            var keys = new HashSet<string>();
            var incoming = new List<(string Key, SaveInfoSectionDto Dto)>();
            foreach (var s in dto.Sections)
            {
                var baseKey = SlugHelper.ToSlug(string.IsNullOrWhiteSpace(s.Key) ? s.Title : s.Key);
                var key = baseKey;
                for (var n = 2; !keys.Add(key); n++) key = $"{baseKey}-{n}";
                incoming.Add((key, s));
            }
            foreach (var section in entity.InfoSections.Where(s => !keys.Contains(s.Key)).ToList())
                entity.InfoSections.Remove(section);
            for (var i = 0; i < incoming.Count; i++)
            {
                var (key, s) = incoming[i];
                var section = entity.InfoSections.FirstOrDefault(x => x.Key == key);
                if (section == null)
                {
                    section = new ProductInfoSection { Key = key, CreatedBy = userId, CreationDate = DateTime.UtcNow };
                    entity.InfoSections.Add(section);
                }
                section.Title = s.Title.Trim();
                section.ArTitle = Clean(s.ArTitle);
                section.Content = s.Content ?? "";
                section.ArContent = Clean(s.ArContent);
                section.SortOrder = i;
            }
        }

        private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private async Task<string?> CheckReferences(AddProductDto dto)
        {
            var categoryIds = dto.CategoryIds.Distinct().ToList();
            if (categoryIds.Count > 0 && await unitOfWork.Categories.CountAsync(c => categoryIds.Contains(c.Id)) != categoryIds.Count)
                return "One or more categories were not found";

            var imageIds = dto.GalleryImageIds.Append(dto.MainImageId ?? 0).Where(id => id > 0).Distinct().ToList();
            if (imageIds.Count > 0 && await unitOfWork.MediaFiles.CountAsync(m => imageIds.Contains(m.Id)) != imageIds.Count)
                return "One or more images were not found";

            return null;
        }

        private async Task<string?> ResolveSlug(string? requested, string name, int? selfId)
        {
            if (!string.IsNullOrWhiteSpace(requested))
            {
                var slug = requested.Trim().ToLowerInvariant();
                return await unitOfWork.Products.AnyAsync(p => p.Slug == slug && p.Id != selfId) ? null : slug;
            }

            var baseSlug = SlugHelper.ToSlug(name);
            var candidate = baseSlug;
            for (var i = 2; await unitOfWork.Products.AnyAsync(p => p.Slug == candidate && p.Id != selfId); i++)
                candidate = $"{baseSlug}-{i}";
            return candidate;
        }
    }
}
