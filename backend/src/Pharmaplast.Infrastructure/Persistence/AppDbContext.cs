using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Pharmaplast.Domain.Entities.ApplicationUserEntities;
using Pharmaplast.Domain.Entities.CatalogEntities;
using Pharmaplast.Domain.Entities.ContentEntities;
using Pharmaplast.Domain.Entities.InquiryEntities;
using Pharmaplast.Domain.Entities.MediaEntities;

namespace Pharmaplast.Infrastructure.Persistence
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // One DbSet per entity (needed for migrations + UnitOfWork repositories)
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductInfoSection> ProductInfoSections { get; set; }
        public DbSet<MediaFile> MediaFiles { get; set; }
        public DbSet<QuoteRequest> QuoteRequests { get; set; }
        public DbSet<QuoteRequestItem> QuoteRequestItems { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<ContentItem> ContentItems { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Translation> Translations { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ── Identity tables: friendly names (default is AspNetUsers...) ─────────────
            builder.Entity<ApplicationUser>().ToTable("Users");
            builder.Entity<ApplicationRole>().ToTable("Roles");
            builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
            builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
            builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
            builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");

            builder.Entity<ApplicationUserRole>(b =>
            {
                b.HasOne(r => r.User).WithMany(u => u.UsersRoles).HasForeignKey(r => r.UserId).IsRequired();
                b.HasOne(r => r.Role).WithMany(r => r.UsersRoles).HasForeignKey(r => r.RoleId).IsRequired();
            });

            // ── Catalogue ───────────────────────────────────────────────────────────────
            builder.Entity<Category>(b =>
            {
                b.HasIndex(c => c.Slug).IsUnique();
                b.HasIndex(c => c.LegacyWpId);
                b.HasOne(c => c.Parent).WithMany(c => c.Children)
                 .HasForeignKey(c => c.ParentId).OnDelete(DeleteBehavior.Restrict);
                b.HasOne(c => c.Image).WithMany()
                 .HasForeignKey(c => c.ImageId).OnDelete(DeleteBehavior.SetNull);
                b.HasOne(c => c.Icon).WithMany()
                 .HasForeignKey(c => c.IconId).OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<Product>(b =>
            {
                b.HasIndex(p => p.Slug).IsUnique();
                b.HasIndex(p => p.LegacyWpId);
                b.HasIndex(p => p.IsActive);
                b.HasOne(p => p.MainImage).WithMany()
                 .HasForeignKey(p => p.MainImageId).OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<ProductCategory>(b =>
            {
                b.HasKey(pc => new { pc.ProductId, pc.CategoryId });
                b.HasIndex(pc => pc.CategoryId);
                // The link rows belong to the product: they go when the product goes. A category with products cannot be deleted.
                b.HasOne(pc => pc.Product).WithMany(p => p.ProductCategories)
                 .HasForeignKey(pc => pc.ProductId).OnDelete(DeleteBehavior.Cascade);
                b.HasOne(pc => pc.Category).WithMany(c => c.ProductCategories)
                 .HasForeignKey(pc => pc.CategoryId).OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<ProductImage>(b =>
            {
                b.HasIndex(pi => new { pi.ProductId, pi.SortOrder });
                b.HasOne(pi => pi.Product).WithMany(p => p.Images)
                 .HasForeignKey(pi => pi.ProductId).OnDelete(DeleteBehavior.Cascade);
                b.HasOne(pi => pi.MediaFile).WithMany()
                 .HasForeignKey(pi => pi.MediaFileId).OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<ProductInfoSection>(b =>
            {
                b.HasIndex(s => new { s.ProductId, s.Key }).IsUnique();
                b.HasOne(s => s.Product).WithMany(p => p.InfoSections)
                 .HasForeignKey(s => s.ProductId).OnDelete(DeleteBehavior.Cascade);
            });

            // ── Media ───────────────────────────────────────────────────────────────────
            builder.Entity<MediaFile>(b =>
            {
                b.HasIndex(m => m.StoragePath).IsUnique();
                b.HasIndex(m => m.LegacyWpId);
            });

            // ── Inquiries ───────────────────────────────────────────────────────────────
            builder.Entity<QuoteRequest>(b =>
            {
                b.Property(q => q.Status).HasConversion<string>().HasMaxLength(20);
                b.HasIndex(q => new { q.Status, q.CreationDate });
            });

            builder.Entity<QuoteRequestItem>(b =>
            {
                b.HasOne(i => i.QuoteRequest).WithMany(q => q.Items)
                 .HasForeignKey(i => i.QuoteRequestId).OnDelete(DeleteBehavior.Cascade);
                // Keep the request (with its ProductName snapshot) if a product is ever deleted.
                b.HasOne(i => i.Product).WithMany()
                 .HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<ContactMessage>(b => b.HasIndex(m => new { m.IsRead, m.CreationDate }));

            // ── Site content ────────────────────────────────────────────────────────────
            builder.Entity<ContentItem>(b =>
            {
                b.HasIndex(i => new { i.Section, i.SortOrder });
                b.HasOne(i => i.Image).WithMany().HasForeignKey(i => i.ImageId).OnDelete(DeleteBehavior.Restrict);
            });

            // One value per (entity, field, language). Looked up by (type, language, id).
            builder.Entity<Translation>(b =>
            {
                b.HasIndex(t => new { t.EntityType, t.EntityId, t.Field, t.Lang }).IsUnique();
                b.HasIndex(t => new { t.EntityType, t.Lang, t.EntityId });
            });

            builder.Entity<Post>(b =>
            {
                b.HasIndex(p => p.Slug).IsUnique();
                b.HasIndex(p => new { p.Kind, p.IsActive, p.PublishedAt });
                b.Property(p => p.Kind).HasConversion<string>().HasMaxLength(20);
                b.HasOne(p => p.Image).WithMany().HasForeignKey(p => p.ImageId).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
