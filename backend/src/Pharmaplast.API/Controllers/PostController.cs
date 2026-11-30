using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmaplast.Application.DTOs.Content;
using Pharmaplast.Application.IServices;
using Pharmaplast.Domain.Constants;

namespace Pharmaplast.API.Controllers
{
    /// <summary>ADMIN: blog articles and events.</summary>
    [Authorize(Roles = RoleNames.Staff)]
    public class PostController(IPostService postService) : BaseApiController
    {
        [HttpGet("GetPosts")]
        public async Task<IActionResult> GetPosts([FromQuery] AdminPostFilterDto filter)
            => ToActionResult(await postService.GetPosts(filter));

        [HttpGet("GetPostById/{id:int}")]
        public async Task<IActionResult> GetPostById(int id)
            => ToActionResult(await postService.GetPostById(id));

        [HttpPost("AddPost")]
        public async Task<IActionResult> AddPost([FromBody] AddPostDto dto)
            => ToActionResult(await postService.AddPost(dto, CurrentUserId));

        [HttpPut("EditPost")]
        public async Task<IActionResult> EditPost([FromBody] EditPostDto dto)
            => ToActionResult(await postService.EditPost(dto, CurrentUserId));

        [HttpDelete("DeletePost/{id:int}")]
        public async Task<IActionResult> DeletePost(int id)
            => ToActionResult(await postService.DeletePost(id));
    }
}
