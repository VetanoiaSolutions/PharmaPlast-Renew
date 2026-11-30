using Pharmaplast.Application.DTOs.Catalog;
using Xunit;

namespace Pharmaplast.Tests
{
    public class CatalogServiceTests
    {
        [Fact]
        public async Task Hidden_products_and_their_empty_categories_are_not_public()
        {
            using var uow = TestDb.NewUnitOfWork();
            var wound = await Seed.Category(uow, "Wound Care");
            var foam = await Seed.Category(uow, "Foam Dressings", wound);
            var empty = await Seed.Category(uow, "Empty");
            await Seed.Product(uow, "Espuma", foam);
            await Seed.Product(uow, "Secret", empty, active: false);

            var tree = (await Services.Catalog(uow).GetCategoryTree()).Data!;

            var root = Assert.Single(tree);                       // "Empty" only holds a hidden product
            Assert.Equal("wound-care", root.Slug);
            Assert.Equal(1, root.ProductCount);                   // counts the sub-category's product
            Assert.Equal("foam-dressings", Assert.Single(root.Children).Slug);
        }

        [Fact]
        public async Task An_inactive_parent_hides_its_whole_branch()
        {
            using var uow = TestDb.NewUnitOfWork();
            var parent = await Seed.Category(uow, "Retired", active: false);
            var child = await Seed.Category(uow, "Old Child", parent);
            await Seed.Product(uow, "Old Product", child);

            var catalog = Services.Catalog(uow);
            Assert.Empty((await catalog.GetCategoryTree()).Data!);
            Assert.False((await catalog.GetCategoryBySlug("old-child")).IsSuccess);
        }

        [Fact]
        public async Task Category_filter_includes_sub_categories_and_search_ignores_case()
        {
            using var uow = TestDb.NewUnitOfWork();
            var wound = await Seed.Category(uow, "Wound Care");
            var foam = await Seed.Category(uow, "Foam Dressings", wound);
            var tapes = await Seed.Category(uow, "Tapes");
            await Seed.Product(uow, "Espuma Adhesive", foam);
            await Seed.Product(uow, "Pharmacoll", wound);
            await Seed.Product(uow, "Silk Tape", tapes);

            var catalog = Services.Catalog(uow);
            var inWound = await catalog.GetProducts(new CatalogProductFilterDto { Category = "wound-care" });
            Assert.Equal(2, inWound.PaginationHeader.TotalItems);

            var search = await catalog.GetProducts(new CatalogProductFilterDto { Search = "ESPUMA" });
            Assert.Equal("Espuma Adhesive", Assert.Single(search.Data!).Name);
        }

        [Fact]
        public async Task Hidden_product_page_is_not_found()
        {
            using var uow = TestDb.NewUnitOfWork();
            var c = await Seed.Category(uow, "Tapes");
            await Seed.Product(uow, "Draft Tape", c, active: false);

            Assert.False((await Services.Catalog(uow).GetProductBySlug("draft-tape")).IsSuccess);
        }

        [Fact]
        public async Task Category_breadcrumb_goes_from_root_to_the_category()
        {
            using var uow = TestDb.NewUnitOfWork();
            var wound = await Seed.Category(uow, "Wound Care");
            var foam = await Seed.Category(uow, "Foam Dressings", wound);
            await Seed.Product(uow, "Espuma", foam);

            var page = (await Services.Catalog(uow).GetCategoryBySlug("foam-dressings")).Data!;
            Assert.Equal(new[] { "wound-care", "foam-dressings" }, page.Breadcrumb.Select(b => b.Slug));
        }
    }
}
