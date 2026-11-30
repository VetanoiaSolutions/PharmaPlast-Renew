using Pharmaplast.Application.DTOs.Media;

// ADMIN product DTOs.
namespace Pharmaplast.Application.DTOs.Product
{
    public class SaveInfoSectionDto
    {
        /// <summary>Stable key, e.g. "indications". Generated from Title when empty.</summary>
        public string? Key { get; set; }
        public string Title { get; set; } = null!;
        public string? ArTitle { get; set; }
        public string Content { get; set; } = "";
        public string? ArContent { get; set; }
    }

    public class AddProductDto
    {
        public string Name { get; set; } = null!;
        public string? ArName { get; set; }
        /// <summary>Optional: generated from Name when empty.</summary>
        public string? Slug { get; set; }
        public string? Sku { get; set; }
        public string? ShortDescription { get; set; }
        public string? ArShortDescription { get; set; }
        public bool IsNew { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public List<int> CategoryIds { get; set; } = new();
        public int? MainImageId { get; set; }
        /// <summary>Gallery in display order.</summary>
        public List<int> GalleryImageIds { get; set; } = new();
        /// <summary>Info sections in display order.</summary>
        public List<SaveInfoSectionDto> Sections { get; set; } = new();
    }

    public class EditProductDto : AddProductDto
    {
        public int Id { get; set; }
    }

    public class AdminProductListItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? ArName { get; set; }
        public string Slug { get; set; } = null!;
        public string? Sku { get; set; }
        public bool IsActive { get; set; }
        public bool IsNew { get; set; }
        public string? ImageUrl { get; set; }
        public List<string> CategoryNames { get; set; } = new();
        public DateTime? ModifiedDate { get; set; }
    }

    public class AdminInfoSectionDto : SaveInfoSectionDto
    {
        public int Id { get; set; }
    }

    public class AdminProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? ArName { get; set; }
        public string Slug { get; set; } = null!;
        public string? Sku { get; set; }
        public string? ShortDescription { get; set; }
        public string? ArShortDescription { get; set; }
        public bool IsNew { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public List<int> CategoryIds { get; set; } = new();
        public MediaDto? MainImage { get; set; }
        public List<MediaDto> Gallery { get; set; } = new();
        public List<AdminInfoSectionDto> Sections { get; set; } = new();
        public DateTime CreationDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }

    public class AdminProductFilterDto
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }
}
