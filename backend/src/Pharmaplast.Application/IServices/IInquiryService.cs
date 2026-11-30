using Pharmaplast.Application.DTOs.Inquiry;
using Pharmaplast.Application.Responses;

namespace Pharmaplast.Application.IServices
{
    /// <summary>Quote requests and contact messages: submitted by visitors, handled by staff.</summary>
    public interface IInquiryService
    {
        Task<ServiceResult<int>> SubmitQuote(SubmitQuoteDto dto);
        Task<ServiceResult<int>> SubmitContact(SubmitContactDto dto);

        Task<ServiceResultWithHeader<List<QuoteListItemDto>>> GetQuotes(QuoteFilterDto filter);
        Task<ServiceResult<QuoteDetailDto>> GetQuoteById(int id);
        Task<ServiceResult<int>> UpdateQuote(UpdateQuoteDto dto, string? userId);

        Task<ServiceResultWithHeader<List<ContactMessageDto>>> GetMessages(ContactFilterDto filter);
        Task<ServiceResult<bool>> SetMessageRead(int id, bool isRead, string? userId);
    }
}
