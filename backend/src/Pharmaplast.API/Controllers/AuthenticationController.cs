using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Pharmaplast.API.Extensions;
using Pharmaplast.Application.DTOs.Auth;
using Pharmaplast.Application.IServices;

namespace Pharmaplast.API.Controllers
{
    [AllowAnonymous]
    public class AuthenticationController(IAuthService authService) : BaseApiController
    {
        [HttpPost("login")]
        [EnableRateLimiting(RateLimitPolicies.Login)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
            => ToActionResult(await authService.LoginAsync(request));
    }
}
