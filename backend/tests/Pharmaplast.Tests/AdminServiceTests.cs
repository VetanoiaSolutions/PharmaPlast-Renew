using Pharmaplast.Application.DTOs.Category;
using Pharmaplast.Application.DTOs.Product;
using Xunit;

namespace Pharmaplast.Tests
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task Slug_is_generated_and_made_unique()
        {
            using var uow = TestDb.NewUnitOfWork();
            var service = Services.Categories(uow);

            var first = await service.AddCategory(new AddCategoryDto { Name = "Incise &amp; Surgical Drapes" }, null);
            var second = await service.AddCategory(new AddCategoryDto { Name = "Incise & Surgical Drapes" }, null);

            Assert.Equal("incise-surgical-drapes", (await service.GetCategoryById(first.Data)).Data!.Slug);
            Assert.Equal("incise-surgical-drapes-2", (await service.GetCategoryById(second.Data)).Data!.Slug);
        }

        [Fact]
        public async Task Explicit_slug_that_is_taken_fails()
        {
            using var uow = TestDb.NewUnitOfWork();
            var service = Services.Categories(uow);
            await service.AddCategory(new AddCategoryDto { Name = "Tapes" }, null);

            var result = await service.AddCategory(new AddCategoryDto { Name = "Other", Slug = "tapes" }, null);
            Assert.False(result.IsSuccess);
        }

        [Fact]
        public async Task Moving_a_category_under_its_own_child_is_refused()
        {
            using var uow = TestDb.NewUnitOfWork();
            var parent = await Seed.Category(uow, "Parent");
            var child = await Seed.Category(uow, "Child", parent);

            var result = await Services.Categories(uow).EditCategory(
                new EditCategoryDto { Id = parent.Id, Name = "Parent", ParentId = child.Id }, null);

            Assert.False(result.IsSuccess);
            Assert.Contains("own sub-categories", result.ErrorMessages[0]);
        }

        [Fact]
        public async Task Category_with_products_or_children_cannot_be_deleted()
        {
            using var uow = TestDb.NewUnitOfWork();
            var parent = await Seed.Category(uow, "Parent");
            var child = await Seed.Category(uow, "Child", parent);
            await Seed.Product(uow, "Thing", child);

            var service = Services.Categories(uow);
            Assert.False((await service.DeleteCategory(parent.Id)).IsSuccess);
            Assert.False((await service.DeleteCategory(child.Id)).IsSuccess);
        }
    }

    public class ProductServiceTests
    {
        [Fact]
        public async Task Product_needs_at_least_one_existing_category()
        {
            using var uow = TestDb.NewUnitOfWork();
            var service = Services.Products(uow);

            Assert.False((await service.AddProduct(new AddProductDto { Name = "Mop" }, null)).IsSuccess);
            Assert.False((await service.AddProduct(new AddProductDto { Name = "Mop", CategoryIds = { 999 } }, null)).IsSuccess);
        }

        [Fact]
        public async Task Edit_replaces_categories_and_sections_in_the_new_order()
        {
            using var uow = TestDb.NewUnitOfWork();
            var a = await Seed.Category(uow, "A");
            var b = await Seed.Category(uow, "B");
            var service = Services.Products(uow);

            var id = (await service.AddProduct(new AddProductDto
            {
                Name = "Espuma",
                CategoryIds = { a.Id },
                Sections = { new() { Title = "Indications", Content = "x" }, new() { Title = "Precautions", Content = "y" } }
            }, null)).Data;

            var edit = await service.EditProduct(new EditProductDto
            {
                Id = id,
                Name = "Espuma",
                CategoryIds = { b.Id },
                Sections = { new() { Key = "precautions", Title = "Precautions", Content = "y2" }, new() { Title = "Storage", Content = "z" } }
            }, null);
            Assert.True(edit.IsSuccess, string.Join(", ", edit.ErrorMessages));

            var saved = (await service.GetProductById(id)).Data!;
            Assert.Equal(new[] { b.Id }, saved.CategoryIds);
            Assert.Equal(new[] { "precautions", "storage" }, saved.Sections.Select(s => s.Key));
            Assert.Equal("y2", saved.Sections[0].Content);
        }
    }
}
