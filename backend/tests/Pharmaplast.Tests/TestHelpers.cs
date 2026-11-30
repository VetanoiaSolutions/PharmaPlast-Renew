using Microsoft.Extensions.Options;
using Pharmaplast.Application.Services;
using Pharmaplast.Application.Validations;
using Pharmaplast.Domain.Entities.CatalogEntities;
using Pharmaplast.Domain.IStorage;
using Pharmaplast.Domain.Setting;
using Pharmaplast.Infrastructure.Persistence.Repositories;

namespace Pharmaplast.Tests
{
    /// <summary>In-memory IFileStorage: records saved/deleted paths instead of touching the disk.</summary>
    public class FakeStorage : IFileStorage
    {
        public Dictionary<string, byte[]> Files { get; } = new();

        public async Task<string> SaveAsync(Stream content, string relativePath, CancellationToken ct = default)
        {
            using var ms = new MemoryStream();
            await content.CopyToAsync(ms, ct);
            Files[relativePath] = ms.ToArray();
            return relativePath;
        }

        public Task DeleteAsync(string relativePath, CancellationToken ct = default) { Files.Remove(relativePath); return Task.CompletedTask; }
        public Task<bool> ExistsAsync(string relativePath, CancellationToken ct = default) => Task.FromResult(Files.ContainsKey(relativePath));
        public string GetPublicUrl(string relativePath) => "/uploads/" + relativePath;
    }

    public static class Services
    {
        public static CategoryService Categories(UnitOfWork uow) => new(uow, new FakeStorage(), new AddCategoryDtoValidator(), new EditCategoryDtoValidator());
        public static ProductService Products(UnitOfWork uow) => new(uow, new FakeStorage(), new AddProductDtoValidator(), new EditProductDtoValidator());
        public static CatalogService Catalog(UnitOfWork uow) => new(uow, new FakeStorage());
        public static InquiryService Inquiries(UnitOfWork uow) => new(uow, new SubmitQuoteDtoValidator(), new SubmitContactDtoValidator(), new UpdateQuoteDtoValidator());
        public static ContentService Content(UnitOfWork uow) => new(uow, new FakeStorage(), new AddContentItemDtoValidator(), new EditContentItemDtoValidator());
        public static PostService Posts(UnitOfWork uow) => new(uow, new FakeStorage(), new AddPostDtoValidator(), new EditPostDtoValidator());
        public static MediaService Media(UnitOfWork uow, FakeStorage storage)
            => new(uow, storage, Options.Create(new StorageSettings { MaxUploadBytes = 1024 * 1024 }), new EditMediaDtoValidator());
    }

    public static class Seed
    {
        public static async Task<Category> Category(UnitOfWork uow, string name, Category? parent = null, bool active = true)
        {
            var c = new Category { Name = name, Slug = Pharmaplast.Application.Helpers.SlugHelper.ToSlug(name), ParentId = parent?.Id, IsActive = active };
            await uow.Categories.AddAsync(c);
            await uow.CompleteAsync();
            return c;
        }

        public static async Task<Product> Product(UnitOfWork uow, string name, Category category, bool active = true)
        {
            var p = new Product { Name = name, Slug = Pharmaplast.Application.Helpers.SlugHelper.ToSlug(name), IsActive = active };
            p.ProductCategories.Add(new ProductCategory { CategoryId = category.Id });
            await uow.Products.AddAsync(p);
            await uow.CompleteAsync();
            return p;
        }
    }
}
