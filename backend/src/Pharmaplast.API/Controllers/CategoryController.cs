using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmaplast.Application.DTOs.Category;
using Pharmaplast.Application.IServices;
using Pharmaplast.Domain.Constants;

namespace Pharmaplast.API.Controllers
{
    /// <summary>ADMIN category management.</summary>
    [Authorize(Roles = RoleNames.Staff)]
    public class CategoryController(ICategoryService categoryService) : BaseApiController
    {
        [HttpPost("AddCategory")]
        public async Task<IActionResult> AddCategory([FromBody] AddCategoryDto dto)
            => ToActionResult(await categoryService.AddCategory(dto, CurrentUserId));

        [HttpPut("EditCategory")]
        public async Task<IActionResult> EditCategory([FromBody] EditCategoryDto dto)
            => ToActionResult(await categoryService.EditCategory(dto, CurrentUserId));

        [HttpGet("GetCategoryById/{id:int}")]
        public async Task<IActionResult> GetCategoryById(int id)
            => ToActionResult(await categoryService.GetCategoryById(id));

        [HttpGet("GetAllCategories")]
        public async Task<IActionResult> GetAllCategories()
            => ToActionResult(await categoryService.GetAllCategories());

        [HttpDelete("DeleteCategory/{id:int}")]
        public async Task<IActionResult> DeleteCategory(int id)
            => ToActionResult(await categoryService.DeleteCategory(id));
    }
}
