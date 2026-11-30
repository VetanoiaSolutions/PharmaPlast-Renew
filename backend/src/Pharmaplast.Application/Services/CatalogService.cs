using Microsoft.EntityFrameworkCore;
using Pharmaplast.Application.DTOs.Catalog;
using Pharmaplast.Application.DTOs.Media;
using Pharmaplast.Application.Helpers;
using Pharmaplast.Domain.Constants;
using Pharmaplast.Application.IServices;
using Pharmaplast.Application.Responses;
using Pharmaplast.Domain.Entities.CatalogEntities;
using Pharmaplast.Domain.Helper;
using Pharmaplast.Domain.IRepository;
using Pharmaplast.Domain.IStorage;

namespace Pharmaplast.Application.Services
{
    /// <summary>
    /// Public catalogue. Visibility rules (one place):
    ///  - a product is visible when IsActive;
    ///  - a category is visible when it and every ancestor are IsActive AND it (or a sub-category) holds a visible product.
    /// </summary>
    public class CatalogService(IUnitOfWork unitOfWork, IFileStorage storage) : ICatalogService
    {
        private const int MaxPageSize = 60;

        public async Task<ServiceResult<List<CategoryNodeDto>>> GetCategoryTree(string? lang = null)
            => ServiceResult<List<CategoryNodeDto>>.Success((await BuildVisibleTree(lang)).Roots);

        public async Task<ServiceResult<CategoryPageDto>> GetCategoryBySlug(string slug, string? lang = null)
        {
            var tree = await BuildVisibleTree(lang);
            if (!tree.BySlug.TryGetValue(slug, out var node))
                return ServiceResult<CategoryPageDto>.Fail("Category not found");

            var breadcrumb = new List<CategoryRefDto>();
            for (int? id = node.Id; id != null && tree.ById.TryGetValue(id.Value, out var current); id = tree.ParentOf.GetValueOrDefault(id.Value))
                breadcrumb.Insert(0, new CategoryRefDto { Id = current.Id, Name = current.Name, ArName = current.ArName, Slug = current.Slug });

            return ServiceResult<CategoryPageDto>.Success(new CategoryPageDto { Category = node, Breadcrumb = breadcrumb });
        }

        public async Task<ServiceResultWithHeader<List<ProductCardDto>>> GetProducts(CatalogProductFilterDto filter)
        {
            var pageSize = Math.Clamp(filter.PageSize, 1, MaxPageSize);
            var query = unitOfWork.Products.FindAllQueryable(p => p.IsActive).AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.Category))
            {
                var tree = await BuildVisibleTree(filter.Lang);
                if (!tree.BySlug.TryGetValue(filter.Category.Trim(), out var node))
                    return PagedResult.Fail<ProductCardDto>(new[] { "Category not found" });
                var ids = SubtreeIds(node).ToList();
                query = query.Where(p => p.ProductCategories.Any(pc => ids.Contains(pc.CategoryId)));
            }

            var search = filter.Search?.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                var lower = search.ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(lower)
                                         || (p.Sku != null && p.Sku.ToLower().Contains(lower))
                                         || (p.ArName != null && p.ArName.Contains(search)));
            }

            if (filter.IsNew == true)
                query = query.Where(p => p.IsNew);

            var page = await PagedList<ProductCardDto>.CreateAsync(
                query.OrderBy(p => p.SortOrder).ThenBy(p => p.Name).Select(CardProjection),
                filter.PageNumber, pageSize);

            foreach (var card in page) card.ImageUrl = Url(card.ImageUrl);
            await TranslateCards(page, filter.Lang);
            return PagedResult.From(page);
        }

        public async Task<ServiceResult<ProductDetailDto>> GetProductBySlug(string slug)
        {
            var product = await unitOfWork.Products.FindAllQueryable(p => p.Slug == slug && p.IsActive).AsNoTracking()
                .Include(p => p.MainImage)
                .Include(p => p.Images).ThenInclude(i => i.MediaFile)
                .Include(p => p.InfoSections)
                .Include(p => p.ProductCategories).ThenInclude(pc => pc.Category)
                .FirstOrDefaultAsync();

            if (product == null)
                return ServiceResult<ProductDetailDto>.Fail("Product not found");

            var images = new List<MediaDto>();
            if (product.MainImage != null) images.Add(MediaDto.FromEntity(product.MainImage, storage.GetPublicUrl));
            images.AddRange(product.Images
                .Where(i => i.MediaFile != null && i.MediaFileId != product.MainImageId)
                .OrderBy(i => i.SortOrder)
                .Select(i => MediaDto.FromEntity(i.MediaFile!, storage.GetPublicUrl)));

            var tree = await BuildVisibleTree();
            var categories = product.ProductCategories
                .Where(pc => tree.ById.ContainsKey(pc.CategoryId))
                .Select(pc => tree.ById[pc.CategoryId])
                .OrderBy(c => c.Name)
                .Select(c => new CategoryRefDto { Id = c.Id, Name = c.Name, ArName = c.ArName, Slug = c.Slug })
                .ToList();

            var categoryIds = product.ProductCategories.Select(pc => pc.CategoryId).ToList();
            var related = await unitOfWork.Products
                .FindAllQueryable(p => p.IsActive && p.Id != product.Id && p.ProductCategories.Any(pc => categoryIds.Contains(pc.CategoryId)))
                .AsNoTracking()
                .OrderBy(p => p.SortOrder).ThenBy(p => p.Name)
                .Select(CardProjection)
                .Take(4)
                .ToListAsync();
            foreach (var card in related) card.ImageUrl = Url(card.ImageUrl);

            return ServiceResult<ProductDetailDto>.Success(new ProductDetailDto
            {
                Id = product.Id,
                Name = product.Name,
                ArName = product.ArName,
                Slug = product.Slug,
                Sku = product.Sku,
                ShortDescription = product.ShortDescription,
                ArShortDescription = product.ArShortDescription,
                IsNew = product.IsNew,
                ImageUrl = images.FirstOrDefault()?.Url,
                Images = images,
                Categories = categories,
                Sections = product.InfoSections
                    .Where(s => !string.IsNullOrWhiteSpace(s.Content) || !string.IsNullOrWhiteSpace(s.ArContent))
                    .OrderBy(s => s.SortOrder)
                    .Select(s => new InfoSectionDto { Key = s.Key, Title = s.Title, ArTitle = s.ArTitle, Content = s.Content, ArContent = s.ArContent })
                    .ToList(),
                Related = related
            });
        }

        // ── helpers ────────────────────────────────────────────────────────────────

        /// <summary>ImageUrl holds the storage PATH here; callers turn it into a URL after the query runs.</summary>
        private static readonly System.Linq.Expressions.Expression<Func<Product, ProductCardDto>> CardProjection = p => new ProductCardDto
        {
            Id = p.Id,
            Name = p.Name,
            ArName = p.ArName,
            Slug = p.Slug,
            ShortDescription = p.ShortDescription,
            ArShortDescription = p.ArShortDescription,
            IsNew = p.IsNew,
            ImageUrl = p.MainImage == null ? null : (p.MainImage.ThumbPath ?? p.MainImage.StoragePath)
        };

        /// <summary>Product cards in an overlay language: translated name and short description, English as fallback.</summary>
        private async Task TranslateCards(IList<ProductCardDto> cards, string? lang)
        {
            if (!Languages.UsesOverlay(lang) || cards.Count == 0) return;
            var overlay = await TranslationOverlay.LoadAsync(unitOfWork, lang, TranslatableTypes.Product, cards.Select(c => c.Id).ToList());
            foreach (var card in cards)
            {
                card.Name = overlay.Get(card.Id, TranslatableFields.Name, card.Name)!;
                card.ShortDescription = overlay.Get(card.Id, TranslatableFields.ShortDescription, card.ShortDescription);
            }
        }

        private string? Url(string? path) => string.IsNullOrEmpty(path) ? null : storage.GetPublicUrl(path);

        private static IEnumerable<int> SubtreeIds(CategoryNodeDto node)
            => new[] { node.Id }.Concat(node.Children.SelectMany(SubtreeIds));

        private sealed class CategoryRow
        {
            public int Id { get; init; }
            public int? ParentId { get; init; }
            public bool IsActive { get; init; }
            public string Name { get; set; } = null!;
            public string? ArName { get; init; }
            public string Slug { get; init; } = null!;
            public string? Description { get; set; }
            public string? ArDescription { get; init; }
            public int SortOrder { get; init; }
            public string? ImagePath { get; init; }
            public string? IconPath { get; init; }
        }

        private sealed class VisibleTree
        {
            public List<CategoryNodeDto> Roots { get; } = new();
            public Dictionary<int, CategoryNodeDto> ById { get; } = new();
            public Dictionary<string, CategoryNodeDto> BySlug { get; } = new(StringComparer.Ordinal);
            public Dictionary<int, int?> ParentOf { get; } = new();
        }

        /// <summary>Loads all categories (a few hundred rows) and builds the visible tree in memory.</summary>
        private async Task<VisibleTree> BuildVisibleTree(string? lang = null)
        {
            var categories = await unitOfWork.Categories.FindAllQueryable(c => true).AsNoTracking()
                .Select(c => new CategoryRow
                {
                    Id = c.Id, ParentId = c.ParentId, IsActive = c.IsActive, Name = c.Name, ArName = c.ArName, Slug = c.Slug,
                    Description = c.Description, ArDescription = c.ArDescription, SortOrder = c.SortOrder,
                    ImagePath = c.Image == null ? null : (c.Image.ThumbPath ?? c.Image.StoragePath),
                    IconPath = c.Icon == null ? null : c.Icon.StoragePath
                })
                .ToListAsync();

            if (Languages.UsesOverlay(lang))
            {
                var overlay = await TranslationOverlay.LoadAsync(unitOfWork, lang, TranslatableTypes.Category, categories.Select(c => c.Id).ToList());
                foreach (var c in categories)
                {
                    c.Name = overlay.Get(c.Id, TranslatableFields.Name, c.Name)!;
                    c.Description = overlay.Get(c.Id, TranslatableFields.Description, c.Description);
                }
            }

            var links = await unitOfWork.ProductCategories.FindAllQueryable(pc => pc.Product!.IsActive).AsNoTracking()
                .Select(pc => new { pc.CategoryId, pc.ProductId })
                .ToListAsync();
            var productsByCategory = links.GroupBy(l => l.CategoryId).ToDictionary(g => g.Key, g => g.Select(l => l.ProductId).ToHashSet());

            var childrenOf = categories.ToLookup(c => c.ParentId);
            var tree = new VisibleTree();

            // Depth-first from the roots; an inactive category hides its whole branch. Returns the product ids of the subtree.
            HashSet<int> Visit(CategoryRow c, List<CategoryNodeDto> siblings, int depth)
            {
                var node = new CategoryNodeDto
                {
                    Id = c.Id, Name = c.Name, ArName = c.ArName, Slug = c.Slug,
                    Description = c.Description, ArDescription = c.ArDescription, ImageUrl = Url(c.ImagePath), IconUrl = Url(c.IconPath)
                };
                var productIds = productsByCategory.TryGetValue(c.Id, out var own) ? new HashSet<int>(own) : new HashSet<int>();

                if (depth < 10)   // guards against a corrupted parent loop
                    foreach (var child in childrenOf[c.Id].Where(x => x.IsActive).OrderBy(x => x.SortOrder).ThenBy(x => x.Name))
                        productIds.UnionWith(Visit(child, node.Children, depth + 1));

                node.ProductCount = productIds.Count;
                if (node.ProductCount > 0)
                {
                    siblings.Add(node);
                    tree.ById[node.Id] = node;
                    tree.BySlug[node.Slug] = node;
                    tree.ParentOf[node.Id] = c.ParentId;
                }
                return productIds;
            }

            foreach (var root in childrenOf[null].Where(x => x.IsActive).OrderBy(x => x.SortOrder).ThenBy(x => x.Name))
                Visit(root, tree.Roots, 0);

            return tree;
        }
    }
}
