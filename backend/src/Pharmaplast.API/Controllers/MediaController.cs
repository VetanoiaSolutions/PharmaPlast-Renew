using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmaplast.Application.DTOs.Media;
using Pharmaplast.Application.IServices;
using Pharmaplast.Domain.Constants;

namespace Pharmaplast.API.Controllers
{
    /// <summary>ADMIN media library (product and category images).</summary>
    [Authorize(Roles = RoleNames.Staff)]
    public class MediaController(IMediaService mediaService) : BaseApiController
    {
        /// <summary>multipart/form-data with one field "file". 12 MB request cap (the service enforces the real limit).</summary>
        [HttpPost("UploadImage")]
        [RequestSizeLimit(12 * 1024 * 1024)]
        public async Task<IActionResult> UploadImage(IFormFile file, CancellationToken ct)
        {
            await using var stream = file.OpenReadStream();
            return ToActionResult(await mediaService.UploadImage(stream, file.FileName, file.Length, CurrentUserId, ct));
        }

        [HttpPut("EditMedia")]
        public async Task<IActionResult> EditMedia([FromBody] EditMediaDto dto)
            => ToActionResult(await mediaService.EditMedia(dto, CurrentUserId));

        [HttpGet("GetMedia")]
        public async Task<IActionResult> GetMedia([FromQuery] MediaFilterDto filter)
            => ToActionResult(await mediaService.GetMedia(filter));

        [HttpDelete("DeleteMedia/{id:int}")]
        public async Task<IActionResult> DeleteMedia(int id)
            => ToActionResult(await mediaService.DeleteMedia(id));
    }
}
