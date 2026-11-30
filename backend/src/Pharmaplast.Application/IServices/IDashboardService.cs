using Pharmaplast.Application.DTOs.Dashboard;
using Pharmaplast.Application.Responses;

namespace Pharmaplast.Application.IServices
{
    public interface IDashboardService
    {
        Task<ServiceResult<DashboardDto>> GetSummary();
    }
}
