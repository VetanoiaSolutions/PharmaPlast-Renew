using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmaplast.Application.DTOs.Inquiry;
using Pharmaplast.Application.IServices;
using Pharmaplast.Domain.Constants;

namespace Pharmaplast.API.Controllers
{
    /// <summary>ADMIN: received quote requests and contact messages.</summary>
    [Authorize(Roles = RoleNames.Staff)]
    public class QuoteController(IInquiryService inquiryService) : BaseApiController
    {
        [HttpGet("GetQuotes")]
        public async Task<IActionResult> GetQuotes([FromQuery] QuoteFilterDto filter)
            => ToActionResult(await inquiryService.GetQuotes(filter));

        [HttpGet("GetQuoteById/{id:int}")]
        public async Task<IActionResult> GetQuoteById(int id)
            => ToActionResult(await inquiryService.GetQuoteById(id));

        [HttpPut("UpdateQuote")]
        public async Task<IActionResult> UpdateQuote([FromBody] UpdateQuoteDto dto)
            => ToActionResult(await inquiryService.UpdateQuote(dto, CurrentUserId));

        [HttpGet("GetMessages")]
        public async Task<IActionResult> GetMessages([FromQuery] ContactFilterDto filter)
            => ToActionResult(await inquiryService.GetMessages(filter));

        [HttpPut("SetMessageRead/{id:int}")]
        public async Task<IActionResult> SetMessageRead(int id, [FromQuery] bool isRead = true)
            => ToActionResult(await inquiryService.SetMessageRead(id, isRead, CurrentUserId));
    }
}
