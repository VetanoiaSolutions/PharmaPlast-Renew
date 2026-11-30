using System.ComponentModel.DataAnnotations;
using Pharmaplast.Domain.Entities.MediaEntities;

namespace Pharmaplast.Domain.Entities.CatalogEntities
{
    /// <summary>Product category. Categories form a tree (ParentId). IsActive=false hides it from the public site.</summary>
    public class Category : BaseEntity
    {
        [Required, MaxLength(200)]
        public string Name { get; set; } = null!;
        [MaxLength(200)]
        public string? ArName { get; set; }

        /// <summary>URL segment, unique, lower-case (e.g. "advanced-wound-care").</summary>
        [Required, MaxLength(200)]
        public string Slug { get; set; } = null!;

        public string? Description { get; set; }
        public string? ArDescription { get; set; }

        public int? ParentId { get; set; }
        public Category? Parent { get; set; }
        public virtual ICollection<Category> Children { get; set; } = new List<Category>();

        public int? ImageId { get; set; }
        public MediaFile? Image { get; set; }

        /// <summary>Small line icon shown in the "Browse categories" menu (top-level categories).</summary>
        public int? IconId { get; set; }
        public MediaFile? Icon { get; set; }

        public int SortOrder { get; set; }

        /// <summary>term_id in the old WordPress database (import only; null for categories created here).</summary>
        public long? LegacyWpId { get; set; }

        public virtual ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
    }
}
