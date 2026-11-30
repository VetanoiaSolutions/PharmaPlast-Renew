using Pharmaplast.Application.DTOs.Catalog;
using Pharmaplast.Application.DTOs.Content;
using Pharmaplast.Domain.Entities.ContentEntities;
using Xunit;

namespace Pharmaplast.Tests
{
    public class TranslationTests
    {
        private static async Task Translate(Infrastructure.Persistence.Repositories.UnitOfWork uow, string type, int id, string field, string lang, string value)
        {
            await uow.Translations.AddAsync(new Translation { EntityType = type, EntityId = id, Field = field, Lang = lang, Value = value });
            await uow.CompleteAsync();
        }

        [Fact]
        public async Task Category_tree_uses_the_translation_and_falls_back_to_english()
        {
            using var uow = TestDb.NewUnitOfWork();
            var wound = await Seed.Category(uow, "Wound Care");
            var foam = await Seed.Category(uow, "Foams", wound);
            await Seed.Product(uow, "Espuma", foam);
            await Translate(uow, "Category", wound.Id, "name", "fr", "Soins des plaies");

            var fr = (await Services.Catalog(uow).GetCategoryTree("fr")).Data!;
            Assert.Equal("Soins des plaies", fr[0].Name);
            Assert.Equal("Foams", fr[0].Children[0].Name);           // no French yet -> English

            var en = (await Services.Catalog(uow).GetCategoryTree("en")).Data!;
            Assert.Equal("Wound Care", en[0].Name);                  // English untouched
        }

        [Fact]
        public async Task Product_cards_and_page_content_are_translated()
        {
            using var uow = TestDb.NewUnitOfWork();
            var c = await Seed.Category(uow, "Tapes");
            var p = await Seed.Product(uow, "Silk Tape", c);
            await Translate(uow, "Product", p.Id, "name", "de", "Seidenpflaster");
            var itemId = (await Services.Content(uow).AddItem(new AddContentItemDto { Section = "home.stats", Title = "Customers", Subtitle = "450" }, null)).Data;
            await Translate(uow, "ContentItem", itemId, "title", "de", "Kunden");

            var cards = await Services.Catalog(uow).GetProducts(new CatalogProductFilterDto { Lang = "de" });
            Assert.Equal("Seidenpflaster", Assert.Single(cards.Data!).Name);

            var stats = (await Services.Content(uow).GetPage("home", "de")).Data!["home.stats"];
            Assert.Equal(("Kunden", "450"), (stats[0].Title, stats[0].Subtitle));
        }

        [Fact]
        public async Task Unknown_language_is_ignored()
        {
            using var uow = TestDb.NewUnitOfWork();
            var c = await Seed.Category(uow, "Tapes");
            await Seed.Product(uow, "Silk Tape", c);
            await Translate(uow, "Category", c.Id, "name", "xx", "should not show");
            Assert.Equal("Tapes", (await Services.Catalog(uow).GetCategoryTree("xx")).Data![0].Name);
        }
    }
}
