using CategoryEntity = Pharmaplast.Domain.Entities.CatalogEntities.Category;

// ADMIN category DTOs.
namespace Pharmaplast.Application.DTOs.Category
{
    public class AddCategoryDto
    {
        public string Name { get; set; } = null!;
        public string? ArName { get; set; }
        /// <summary>Optional: generated from Name when empty.</summary>
        public string? Slug { get; set; }
        public string? Description { get; set; }
        public string? ArDescription { get; set; }
        public int? ParentId { get; set; }
        public int? ImageId { get; set; }
        public int? IconId { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public static CategoryEntity ToEntity(AddCategoryDto dto, string slug, string? createdBy) => new()
        {
            Name = dto.Name.Trim(),
            ArName = dto.ArName?.Trim(),
            Slug = slug,
            Description = dto.Description,
            ArDescription = dto.ArDescription,
            ParentId = dto.ParentId,
            ImageId = dto.ImageId,
            IconId = dto.IconId,
            SortOrder = dto.SortOrder,
            IsActive = dto.IsActive,
            CreatedBy = createdBy,
            CreationDate = DateTime.UtcNow
        };
    }

    public class EditCategoryDto : AddCategoryDto
    {
        public int Id { get; set; }
    }

    public class GetCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? ArName { get; set; }
        public string Slug { get; set; } = null!;
        public string? Description { get; set; }
        public string? ArDescription { get; set; }
        public int? ParentId { get; set; }
        public int? ImageId { get; set; }
        public string? ImageUrl { get; set; }
        public int? IconId { get; set; }
        public string? IconUrl { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        /// <summary>Products linked directly to this category (any status).</summary>
        public int ProductCount { get; set; }

        public static GetCategoryDto FromEntity(CategoryEntity e, string? imageUrl, string? iconUrl, int productCount) => new()
        {
            Id = e.Id,
            Name = e.Name,
            ArName = e.ArName,
            Slug = e.Slug,
            Description = e.Description,
            ArDescription = e.ArDescription,
            ParentId = e.ParentId,
            ImageId = e.ImageId,
            ImageUrl = imageUrl,
            IconId = e.IconId,
            IconUrl = iconUrl,
            SortOrder = e.SortOrder,
            IsActive = e.IsActive,
            ProductCount = productCount
        };
    }
}
