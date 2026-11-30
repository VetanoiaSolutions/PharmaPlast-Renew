using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmaplast.Application.IServices;
using Pharmaplast.Domain.Constants;

namespace Pharmaplast.API.Controllers
{
    [Authorize(Roles = RoleNames.Staff)]
    public class DashboardController(IDashboardService dashboardService) : BaseApiController
    {
        [HttpGet("GetSummary")]
        public async Task<IActionResult> GetSummary()
            => ToActionResult(await dashboardService.GetSummary());
    }
}
