using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmaplast.Application.DTOs.Product;
using Pharmaplast.Application.IServices;
using Pharmaplast.Domain.Constants;

namespace Pharmaplast.API.Controllers
{
    /// <summary>ADMIN product management.</summary>
    [Authorize(Roles = RoleNames.Staff)]
    public class ProductController(IProductService productService) : BaseApiController
    {
        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProduct([FromBody] AddProductDto dto)
            => ToActionResult(await productService.AddProduct(dto, CurrentUserId));

        [HttpPut("EditProduct")]
        public async Task<IActionResult> EditProduct([FromBody] EditProductDto dto)
            => ToActionResult(await productService.EditProduct(dto, CurrentUserId));

        [HttpGet("GetProductById/{id:int}")]
        public async Task<IActionResult> GetProductById(int id)
            => ToActionResult(await productService.GetProductById(id));

        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts([FromQuery] AdminProductFilterDto filter)
            => ToActionResult(await productService.GetProducts(filter));

        [HttpDelete("DeleteProduct/{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
            => ToActionResult(await productService.DeleteProduct(id));
    }
}
