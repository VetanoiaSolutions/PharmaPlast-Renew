using Pharmaplast.Domain.Entities.ApplicationUserEntities;
using Pharmaplast.Domain.Entities.CatalogEntities;
using Pharmaplast.Domain.Entities.ContentEntities;
using Pharmaplast.Domain.Entities.InquiryEntities;
using Pharmaplast.Domain.Entities.MediaEntities;
using Pharmaplast.Domain.IRepository;

namespace Pharmaplast.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IBaseRepository<ApplicationUser, string> Users { get; }
        public IBaseRepository<ApplicationRole, string> Roles { get; }
        public IBaseRepository<ApplicationUserRole, string> UsersRoles { get; }

        public IBaseRepository<Category, int> Categories { get; }
        public IBaseRepository<Product, int> Products { get; }
        public IBaseRepository<ProductCategory, int> ProductCategories { get; }
        public IBaseRepository<ProductImage, int> ProductImages { get; }
        public IBaseRepository<ProductInfoSection, int> ProductInfoSections { get; }

        public IBaseRepository<MediaFile, int> MediaFiles { get; }

        public IBaseRepository<QuoteRequest, int> QuoteRequests { get; }
        public IBaseRepository<QuoteRequestItem, int> QuoteRequestItems { get; }
        public IBaseRepository<ContactMessage, int> ContactMessages { get; }

        public IBaseRepository<ContentItem, int> ContentItems { get; }
        public IBaseRepository<Post, int> Posts { get; }
        public IBaseRepository<Translation, int> Translations { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Users = new BaseRepository<ApplicationUser, string>(_context);
            Roles = new BaseRepository<ApplicationRole, string>(_context);
            UsersRoles = new BaseRepository<ApplicationUserRole, string>(_context);

            Categories = new BaseRepository<Category, int>(_context);
            Products = new BaseRepository<Product, int>(_context);
            ProductCategories = new BaseRepository<ProductCategory, int>(_context);
            ProductImages = new BaseRepository<ProductImage, int>(_context);
            ProductInfoSections = new BaseRepository<ProductInfoSection, int>(_context);

            MediaFiles = new BaseRepository<MediaFile, int>(_context);

            QuoteRequests = new BaseRepository<QuoteRequest, int>(_context);
            QuoteRequestItems = new BaseRepository<QuoteRequestItem, int>(_context);
            ContactMessages = new BaseRepository<ContactMessage, int>(_context);

            ContentItems = new BaseRepository<ContentItem, int>(_context);
            Posts = new BaseRepository<Post, int>(_context);
            Translations = new BaseRepository<Translation, int>(_context);
        }

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

        public async Task BeginTransactionAsync() => await _context.Database.BeginTransactionAsync();
        public async Task CommitTransactionAsync() => await _context.Database.CommitTransactionAsync();
        public async Task RollbackTransactionAsync() => await _context.Database.RollbackTransactionAsync();

        public void Dispose() => _context.Dispose();
    }
}
