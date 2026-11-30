using Pharmaplast.Application.DTOs.Inquiry;
using Xunit;

namespace Pharmaplast.Tests
{
    public class InquiryServiceTests
    {
        [Fact]
        public async Task Quote_keeps_only_visible_products_and_snapshots_their_names()
        {
            using var uow = TestDb.NewUnitOfWork();
            var c = await Seed.Category(uow, "Tapes");
            var visible = await Seed.Product(uow, "Silk Tape", c);
            var hidden = await Seed.Product(uow, "Draft Tape", c, active: false);
            var service = Services.Inquiries(uow);

            var result = await service.SubmitQuote(new SubmitQuoteDto
            {
                FullName = "Dr. Test",
                Email = "buyer@example.com",
                Items = { new() { ProductId = visible.Id, Quantity = 100 }, new() { ProductId = hidden.Id }, new() { ProductId = visible.Id } }
            });
            Assert.True(result.IsSuccess, string.Join(", ", result.ErrorMessages));

            var quote = (await service.GetQuoteById(result.Data)).Data!;
            var item = Assert.Single(quote.Items);
            Assert.Equal("Silk Tape", item.ProductName);
            Assert.Equal(100, item.Quantity);
        }

        [Fact]
        public async Task Honeypot_submission_is_accepted_but_not_stored()
        {
            using var uow = TestDb.NewUnitOfWork();
            var result = await Services.Inquiries(uow).SubmitContact(new SubmitContactDto
            {
                FullName = "Bot", Email = "bot@example.com", Message = "spam", Website = "http://spam.example"
            });

            Assert.True(result.IsSuccess);
            Assert.Equal(0, await uow.ContactMessages.CountAsync());
        }

        [Fact]
        public async Task Contact_with_bad_email_fails()
        {
            using var uow = TestDb.NewUnitOfWork();
            var result = await Services.Inquiries(uow).SubmitContact(new SubmitContactDto { FullName = "A", Email = "nope", Message = "hi" });
            Assert.False(result.IsSuccess);
        }
    }
}
