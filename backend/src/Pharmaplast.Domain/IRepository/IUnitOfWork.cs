using Pharmaplast.Domain.Entities.ApplicationUserEntities;
using Pharmaplast.Domain.Entities.CatalogEntities;
using Pharmaplast.Domain.Entities.ContentEntities;
using Pharmaplast.Domain.Entities.InquiryEntities;
using Pharmaplast.Domain.Entities.MediaEntities;

namespace Pharmaplast.Domain.IRepository
{
    /// <summary>
    /// One property per entity. Services depend ONLY on this - never on DbContext.
    /// Adding an entity = add a property here + in UnitOfWork.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        // Identity
        IBaseRepository<ApplicationUser, string> Users { get; }
        IBaseRepository<ApplicationRole, string> Roles { get; }
        IBaseRepository<ApplicationUserRole, string> UsersRoles { get; }

        // Catalogue
        IBaseRepository<Category, int> Categories { get; }
        IBaseRepository<Product, int> Products { get; }
        IBaseRepository<ProductCategory, int> ProductCategories { get; }
        IBaseRepository<ProductImage, int> ProductImages { get; }
        IBaseRepository<ProductInfoSection, int> ProductInfoSections { get; }

        // Media
        IBaseRepository<MediaFile, int> MediaFiles { get; }

        // Inquiries
        IBaseRepository<QuoteRequest, int> QuoteRequests { get; }
        IBaseRepository<QuoteRequestItem, int> QuoteRequestItems { get; }
        IBaseRepository<ContactMessage, int> ContactMessages { get; }

        // Site content
        IBaseRepository<ContentItem, int> ContentItems { get; }
        IBaseRepository<Post, int> Posts { get; }
        IBaseRepository<Translation, int> Translations { get; }

        /// <summary>Single SaveChanges for everything staged on the repositories.</summary>
        Task<int> CompleteAsync();

        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
