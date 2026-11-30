using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Pharmaplast.API.Extensions;
using Pharmaplast.Application.DTOs.Inquiry;
using Pharmaplast.Application.IServices;

namespace Pharmaplast.API.Controllers
{
    /// <summary>PUBLIC forms: quote request and contact. Rate-limited per IP + honeypot field.</summary>
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.PublicForms)]
    public class InquiryController(IInquiryService inquiryService) : BaseApiController
    {
        [HttpPost("quote")]
        public async Task<IActionResult> SubmitQuote([FromBody] SubmitQuoteDto dto)
            => ToActionResult(await inquiryService.SubmitQuote(dto));

        [HttpPost("contact")]
        public async Task<IActionResult> SubmitContact([FromBody] SubmitContactDto dto)
            => ToActionResult(await inquiryService.SubmitContact(dto));
    }
}
