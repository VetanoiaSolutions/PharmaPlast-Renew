using System.ComponentModel.DataAnnotations;

namespace Pharmaplast.Domain.Entities.CatalogEntities
{
    /// <summary>
    /// One titled block of product information ("Indications", "Precautions", "How does it work"...), shown as a tab
    /// or accordion on the product page. Content is HTML (sanitised by the frontend before rendering).
    /// </summary>
    public class ProductInfoSection : BaseEntity
    {
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        /// <summary>Stable machine key, e.g. "indications". Unique per product.</summary>
        [Required, MaxLength(60)]
        public string Key { get; set; } = null!;

        [Required, MaxLength(150)]
        public string Title { get; set; } = null!;
        [MaxLength(150)]
        public string? ArTitle { get; set; }

        public string Content { get; set; } = "";
        public string? ArContent { get; set; }

        public int SortOrder { get; set; }
    }
}
