using Pharmaplast.Domain.Entities.MediaEntities;

namespace Pharmaplast.Domain.Entities.CatalogEntities
{
    /// <summary>One gallery image of a product, in display order. The main image is Product.MainImageId.</summary>
    public class ProductImage : BaseEntity
    {
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public int MediaFileId { get; set; }
        public MediaFile? MediaFile { get; set; }
        public int SortOrder { get; set; }
    }
}
