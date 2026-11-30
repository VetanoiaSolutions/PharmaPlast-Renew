using Microsoft.AspNetCore.Mvc;
using Pharmaplast.Application.Responses;

namespace Pharmaplast.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseApiController : ControllerBase
    {
        /// <summary>Current user id = the "uid" claim written into the JWT by AuthService.</summary>
        protected string? CurrentUserId => User.FindFirst("uid")?.Value;

        /// <summary>
        /// The one place that turns ANY service result (ServiceResult / ServiceResultWithHeader)
        /// into 200 or 400. Controllers contain no logic beyond calling a service and returning this.
        /// </summary>
        protected IActionResult ToActionResult(IServiceResult result)
            => result.IsSuccess ? Ok(result) : BadRequest(result);

        /// <summary>Public "get by slug" pages: a failure means the page does not exist, so answer 404 (correct for SEO).</summary>
        protected IActionResult ToNotFoundOrResult(IServiceResult result)
            => result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
