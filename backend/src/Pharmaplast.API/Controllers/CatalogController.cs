using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmaplast.Application.DTOs.Catalog;
using Pharmaplast.Application.IServices;

namespace Pharmaplast.API.Controllers
{
    /// <summary>
    /// PUBLIC, read-only catalogue for the website. Anonymous on purpose: every anonymous endpoint lives in a
    /// controller whose name says so (Catalog, Inquiry, Authentication), so the public surface is easy to audit.
    /// </summary>
    [AllowAnonymous]
    public class CatalogController(ICatalogService catalogService) : BaseApiController
    {
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategoryTree([FromQuery] string? lang)
            => ToActionResult(await catalogService.GetCategoryTree(lang));

        [HttpGet("categories/{slug}")]
        public async Task<IActionResult> GetCategoryBySlug(string slug, [FromQuery] string? lang)
            => ToNotFoundOrResult(await catalogService.GetCategoryBySlug(slug, lang));

        [HttpGet("products")]
        public async Task<IActionResult> GetProducts([FromQuery] CatalogProductFilterDto filter)
            => ToActionResult(await catalogService.GetProducts(filter));

        [HttpGet("products/{slug}")]
        public async Task<IActionResult> GetProductBySlug(string slug)
            => ToNotFoundOrResult(await catalogService.GetProductBySlug(slug));
    }
}
