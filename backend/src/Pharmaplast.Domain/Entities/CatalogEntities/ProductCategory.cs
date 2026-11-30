namespace Pharmaplast.Domain.Entities.CatalogEntities
{
    /// <summary>Many-to-many link: a product can sit in several categories. Composite key (ProductId, CategoryId).</summary>
    public class ProductCategory
    {
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
