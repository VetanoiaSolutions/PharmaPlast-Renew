using Pharmaplast.Application.DTOs.Media;

// PUBLIC catalogue DTOs: only what a visitor may see. Each carries English + Arabic; the frontend picks the language
// and falls back to English when the Arabic value is empty.
namespace Pharmaplast.Application.DTOs.Catalog
{
    public class CategoryRefDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? ArName { get; set; }
        public string Slug { get; set; } = null!;
    }

    public class CategoryNodeDto : CategoryRefDto
    {
        public string? Description { get; set; }
        public string? ArDescription { get; set; }
        public string? ImageUrl { get; set; }
        public string? IconUrl { get; set; }
        /// <summary>Visible products in this category and all its sub-categories.</summary>
        public int ProductCount { get; set; }
        public List<CategoryNodeDto> Children { get; set; } = new();
    }

    public class CategoryPageDto
    {
        public CategoryNodeDto Category { get; set; } = null!;
        /// <summary>Root first, the category itself last.</summary>
        public List<CategoryRefDto> Breadcrumb { get; set; } = new();
    }

    public class ProductCardDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? ArName { get; set; }
        public string Slug { get; set; } = null!;
        public string? ShortDescription { get; set; }
        public string? ArShortDescription { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsNew { get; set; }
    }

    public class InfoSectionDto
    {
        public string Key { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string? ArTitle { get; set; }
        public string Content { get; set; } = "";
        public string? ArContent { get; set; }
    }

    public class ProductDetailDto : ProductCardDto
    {
        public string? Sku { get; set; }
        /// <summary>Main image first, then the gallery.</summary>
        public List<MediaDto> Images { get; set; } = new();
        public List<CategoryRefDto> Categories { get; set; } = new();
        public List<InfoSectionDto> Sections { get; set; } = new();
        public List<ProductCardDto> Related { get; set; } = new();
    }

    public class CatalogProductFilterDto
    {
        public string? Search { get; set; }
        /// <summary>Category slug. Includes products of its sub-categories.</summary>
        public string? Category { get; set; }
        public bool? IsNew { get; set; }
        /// <summary>Language of names/descriptions (fr, de...). en/ar or empty = English + Arabic columns.</summary>
        public string? Lang { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 24;
    }
}
