using Pharmaplast.Application.DTOs.Dashboard;
using Pharmaplast.Application.IServices;
using Pharmaplast.Application.Responses;
using Pharmaplast.Domain.Enums;
using Pharmaplast.Domain.IRepository;

namespace Pharmaplast.Application.Services
{
    public class DashboardService(IUnitOfWork unitOfWork) : IDashboardService
    {
        public async Task<ServiceResult<DashboardDto>> GetSummary() => ServiceResult<DashboardDto>.Success(new DashboardDto
        {
            ProductsTotal = await unitOfWork.Products.CountAsync(),
            ProductsVisible = await unitOfWork.Products.CountAsync(p => p.IsActive),
            Categories = await unitOfWork.Categories.CountAsync(),
            MediaFiles = await unitOfWork.MediaFiles.CountAsync(),
            NewQuotes = await unitOfWork.QuoteRequests.CountAsync(q => q.Status == QuoteStatus.New),
            UnreadMessages = await unitOfWork.ContactMessages.CountAsync(m => !m.IsRead)
        });
    }
}
