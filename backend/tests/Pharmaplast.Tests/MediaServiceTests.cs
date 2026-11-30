using Pharmaplast.Application.Helpers;
using Xunit;

namespace Pharmaplast.Tests
{
    public class MediaServiceTests
    {
        // Smallest valid PNG header: signature + IHDR declaring 3 x 2 pixels.
        private static readonly byte[] Png =
        {
            0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0x0D, (byte)'I', (byte)'H', (byte)'D', (byte)'R',
            0, 0, 0, 3, 0, 0, 0, 2, 8, 6, 0, 0, 0
        };

        [Fact]
        public void Inspector_reads_png_size_and_rejects_svg()
        {
            var info = ImageInspector.Inspect(Png)!;
            Assert.Equal("image/png", info.ContentType);
            Assert.Equal((3, 2), (info.Width!.Value, info.Height!.Value));

            Assert.Null(ImageInspector.Inspect("<svg onload=alert(1)>"u8.ToArray()));
        }

        [Fact]
        public async Task Upload_uses_the_real_type_not_the_file_name()
        {
            using var uow = TestDb.NewUnitOfWork();
            var storage = new FakeStorage();
            var media = Services.Media(uow, storage);

            var fake = await media.UploadImage(new MemoryStream("<?php echo 1;"u8.ToArray()), "photo.jpg", 13, null);
            Assert.False(fake.IsSuccess);

            var real = await media.UploadImage(new MemoryStream(Png), "My Photo.jpg", Png.Length, null);
            Assert.True(real.IsSuccess);
            Assert.EndsWith(".png", real.Data!.Url);              // stored as what it really is
            Assert.Contains("my-photo-", real.Data.Url);
            Assert.Single(storage.Files);
        }

        [Fact]
        public async Task Image_in_use_cannot_be_deleted()
        {
            using var uow = TestDb.NewUnitOfWork();
            var storage = new FakeStorage();
            var media = Services.Media(uow, storage);
            var image = (await media.UploadImage(new MemoryStream(Png), "a.png", Png.Length, null)).Data!;

            var category = await Seed.Category(uow, "Tapes");
            category.ImageId = image.Id;
            await uow.CompleteAsync();

            Assert.False((await media.DeleteMedia(image.Id)).IsSuccess);
            category.ImageId = null;
            await uow.CompleteAsync();
            Assert.True((await media.DeleteMedia(image.Id)).IsSuccess);
            Assert.Empty(storage.Files);
        }
    }
}

namespace Pharmaplast.Tests
{
    public class MediaInUseByContentTests
    {
        [Fact]
        public async Task Image_used_by_a_page_section_cannot_be_deleted()
        {
            using var uow = TestDb.NewUnitOfWork();
            var storage = new FakeStorage();
            var media = Services.Media(uow, storage);
            byte[] png = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0x0D, (byte)'I', (byte)'H', (byte)'D', (byte)'R', 0, 0, 0, 1, 0, 0, 0, 1, 8, 6, 0, 0, 0 };
            var image = (await media.UploadImage(new MemoryStream(png), "hero.png", png.Length, null)).Data!;
            await Services.Content(uow).AddItem(new Pharmaplast.Application.DTOs.Content.AddContentItemDto { Section = "home.hero", ImageId = image.Id }, null);

            Assert.False((await media.DeleteMedia(image.Id)).IsSuccess);
        }
    }
}
