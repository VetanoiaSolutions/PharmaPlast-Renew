using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmaplast.Application.DTOs.Content;
using Pharmaplast.Application.IServices;
using Pharmaplast.Domain.Constants;

namespace Pharmaplast.API.Controllers
{
    /// <summary>ADMIN: editable page sections.</summary>
    [Authorize(Roles = RoleNames.Staff)]
    public class ContentController(IContentService contentService) : BaseApiController
    {
        [HttpGet("GetSectionItems")]
        public async Task<IActionResult> GetSectionItems([FromQuery] string section)
            => ToActionResult(await contentService.GetSectionItems(section));

        [HttpGet("GetSectionCounts")]
        public async Task<IActionResult> GetSectionCounts()
            => ToActionResult(await contentService.GetSectionCounts());

        [HttpPost("AddItem")]
        public async Task<IActionResult> AddItem([FromBody] AddContentItemDto dto)
            => ToActionResult(await contentService.AddItem(dto, CurrentUserId));

        [HttpPut("EditItem")]
        public async Task<IActionResult> EditItem([FromBody] EditContentItemDto dto)
            => ToActionResult(await contentService.EditItem(dto, CurrentUserId));

        [HttpPut("Reorder")]
        public async Task<IActionResult> Reorder([FromBody] ReorderContentDto dto)
            => ToActionResult(await contentService.Reorder(dto, CurrentUserId));

        [HttpDelete("DeleteItem/{id:int}")]
        public async Task<IActionResult> DeleteItem(int id)
            => ToActionResult(await contentService.DeleteItem(id));
    }
}
