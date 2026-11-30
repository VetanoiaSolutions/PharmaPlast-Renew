using System.ComponentModel.DataAnnotations;
using Pharmaplast.Domain.Entities.MediaEntities;

namespace Pharmaplast.Domain.Entities.CatalogEntities
{
    /// <summary>
    /// A catalogue product. Nothing is sold online, so there is no price: visitors add products to a quote request.
    /// IsActive=false = hidden from the public site (WordPress "draft"/"private").
    /// </summary>
    public class Product : BaseEntity
    {
        [Required, MaxLength(250)]
        public string Name { get; set; } = null!;
        [MaxLength(250)]
        public string? ArName { get; set; }

        [Required, MaxLength(250)]
        public string Slug { get; set; } = null!;

        [MaxLength(100)]
        public string? Sku { get; set; }

        /// <summary>One or two plain-text lines shown on product cards.</summary>
        [MaxLength(1000)]
        public string? ShortDescription { get; set; }
        [MaxLength(1000)]
        public string? ArShortDescription { get; set; }

        /// <summary>Shows a "New" badge.</summary>
        public bool IsNew { get; set; }
        public int SortOrder { get; set; }

        public int? MainImageId { get; set; }
        public MediaFile? MainImage { get; set; }

        /// <summary>post ID in the old WordPress database (import only).</summary>
        public long? LegacyWpId { get; set; }

        public virtual ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
        public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public virtual ICollection<ProductInfoSection> InfoSections { get; set; } = new List<ProductInfoSection>();
    }
}
