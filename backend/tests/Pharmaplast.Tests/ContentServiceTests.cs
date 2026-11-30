using Pharmaplast.Application.DTOs.Content;
using Pharmaplast.Domain.Enums;
using Xunit;

namespace Pharmaplast.Tests
{
    public class ContentServiceTests
    {
        [Fact]
        public async Task Page_returns_only_active_items_of_that_page_in_order()
        {
            using var uow = TestDb.NewUnitOfWork();
            var content = Services.Content(uow);
            await content.AddItem(new AddContentItemDto { Section = "home.hero", Title = "First" }, null);
            await content.AddItem(new AddContentItemDto { Section = "home.hero", Title = "Second" }, null);
            await content.AddItem(new AddContentItemDto { Section = "home.hero", Title = "Hidden", IsActive = false }, null);
            await content.AddItem(new AddContentItemDto { Section = "about.sections", Title = "Other page" }, null);

            var page = (await content.GetPage("home")).Data!;

            Assert.Equal(new[] { "home.hero" }, page.Keys);
            Assert.Equal(new[] { "First", "Second" }, page["home.hero"].Select(i => i.Title));
        }

        [Theory]
        [InlineData("javascript:alert(1)")]
        [InlineData("//evil.example")]
        [InlineData("data:text/html,hi")]
        public async Task Unsafe_links_are_refused(string link)
        {
            using var uow = TestDb.NewUnitOfWork();
            var result = await Services.Content(uow).AddItem(new AddContentItemDto { Section = "home.hero", LinkUrl = link }, null);
            Assert.False(result.IsSuccess);
        }

        [Theory]
        [InlineData("/product/espuma", null)]
        [InlineData("https://drive.google.com/file/d/x/view", null)]
        [InlineData(null, "https://www.youtube.com/watch?v=j22sWnlrg7w")]
        [InlineData(null, "/uploads/2025/06/intro.mp4")]
        public async Task Safe_links_and_videos_are_accepted(string? link, string? video)
        {
            using var uow = TestDb.NewUnitOfWork();
            var result = await Services.Content(uow).AddItem(new AddContentItemDto { Section = "home.hero", LinkUrl = link, VideoUrl = video }, null);
            Assert.True(result.IsSuccess, string.Join(", ", result.ErrorMessages));
        }

        [Fact]
        public async Task Reorder_must_list_exactly_the_items_of_the_section()
        {
            using var uow = TestDb.NewUnitOfWork();
            var content = Services.Content(uow);
            var a = (await content.AddItem(new AddContentItemDto { Section = "home.stats", Title = "A" }, null)).Data;
            var b = (await content.AddItem(new AddContentItemDto { Section = "home.stats", Title = "B" }, null)).Data;

            Assert.False((await content.Reorder(new ReorderContentDto { Section = "home.stats", Ids = { b } }, null)).IsSuccess);
            Assert.True((await content.Reorder(new ReorderContentDto { Section = "home.stats", Ids = { b, a } }, null)).IsSuccess);
            Assert.Equal(new[] { "B", "A" }, (await content.GetSectionItems("home.stats")).Data!.Select(i => i.Title));
        }
    }

    public class PostServiceTests
    {
        [Fact]
        public async Task Drafts_and_future_posts_are_not_public()
        {
            using var uow = TestDb.NewUnitOfWork();
            var posts = Services.Posts(uow);
            await posts.AddPost(new AddPostDto { Title = "Live blog", Kind = PostKind.Blog, PublishedAt = DateTime.UtcNow.AddDays(-1) }, null);
            await posts.AddPost(new AddPostDto { Title = "Draft", Kind = PostKind.Blog, IsActive = false }, null);
            await posts.AddPost(new AddPostDto { Title = "Next month", Kind = PostKind.Event, PublishedAt = DateTime.UtcNow.AddDays(30) }, null);
            await posts.AddPost(new AddPostDto { Title = "Arab Health", Kind = PostKind.Event, PublishedAt = DateTime.UtcNow.AddDays(-2) }, null);

            var all = await posts.GetPublishedPosts(new PublicPostFilterDto());
            Assert.Equal(new[] { "Live blog", "Arab Health" }, all.Data!.Select(p => p.Title));

            var events = await posts.GetPublishedPosts(new PublicPostFilterDto { Kind = PostKind.Event });
            Assert.Equal("arab-health", Assert.Single(events.Data!).Slug);

            Assert.False((await posts.GetPublishedPostBySlug("draft")).IsSuccess);
        }
    }
}
