using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmaplast.Application.DTOs.Content;
using Pharmaplast.Application.IServices;

namespace Pharmaplast.API.Controllers
{
    /// <summary>PUBLIC, read-only page content (sections) and published blog/event posts.</summary>
    [AllowAnonymous]
    public class SiteController(IContentService contentService, IPostService postService) : BaseApiController
    {
        /// <summary>All active sections of a page: GET api/Site/content/home -> { "home.hero": [...], "home.stats": [...] }.</summary>
        [HttpGet("content/{page}")]
        public async Task<IActionResult> GetPage(string page, [FromQuery] string? lang)
            => ToActionResult(await contentService.GetPage(page, lang));

        [HttpGet("posts")]
        public async Task<IActionResult> GetPosts([FromQuery] PublicPostFilterDto filter)
            => ToActionResult(await postService.GetPublishedPosts(filter));

        [HttpGet("posts/{slug}")]
        public async Task<IActionResult> GetPostBySlug(string slug)
            => ToNotFoundOrResult(await postService.GetPublishedPostBySlug(slug));
    }
}
