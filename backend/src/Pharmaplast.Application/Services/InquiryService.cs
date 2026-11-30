using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Pharmaplast.Application.DTOs.Inquiry;
using Pharmaplast.Application.IServices;
using Pharmaplast.Application.Responses;
using Pharmaplast.Domain.Entities.InquiryEntities;
using Pharmaplast.Domain.Helper;
using Pharmaplast.Domain.IRepository;

namespace Pharmaplast.Application.Services
{
    public class InquiryService(
        IUnitOfWork unitOfWork,
        IValidator<SubmitQuoteDto> quoteValidator,
        IValidator<SubmitContactDto> contactValidator,
        IValidator<UpdateQuoteDto> updateQuoteValidator) : IInquiryService
    {
        public async Task<ServiceResult<int>> SubmitQuote(SubmitQuoteDto dto)
        {
            // Honeypot filled => a bot. Answer "success" so it learns nothing, but store nothing.
            if (!string.IsNullOrEmpty(dto.Website))
                return ServiceResult<int>.Success(0);

            var validation = await quoteValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return ServiceResult<int>.Fail(validation.Errors.Select(e => e.ErrorMessage));

            var ids = dto.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await unitOfWork.Products.FindAllQueryable(p => ids.Contains(p.Id) && p.IsActive)
                .Select(p => new { p.Id, p.Name })
                .ToDictionaryAsync(p => p.Id, p => p.Name);
            if (products.Count == 0)
                return ServiceResult<int>.Fail("Your quote list is empty or its products are no longer available");

            var request = new QuoteRequest
            {
                FullName = dto.FullName.Trim(),
                Email = dto.Email.Trim(),
                Phone = Clean(dto.Phone),
                Company = Clean(dto.Company),
                Country = Clean(dto.Country),
                Message = Clean(dto.Message),
                CreationDate = DateTime.UtcNow
            };
            foreach (var item in dto.Items.Where(i => products.ContainsKey(i.ProductId)).GroupBy(i => i.ProductId).Select(g => g.First()))
                request.Items.Add(new QuoteRequestItem
                {
                    ProductId = item.ProductId,
                    ProductName = products[item.ProductId],
                    Quantity = item.Quantity,
                    Note = Clean(item.Note),
                    CreationDate = DateTime.UtcNow
                });

            await unitOfWork.QuoteRequests.AddAsync(request);
            await unitOfWork.CompleteAsync();
            return ServiceResult<int>.Success(request.Id);
        }

        public async Task<ServiceResult<int>> SubmitContact(SubmitContactDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Website))
                return ServiceResult<int>.Success(0);

            var validation = await contactValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return ServiceResult<int>.Fail(validation.Errors.Select(e => e.ErrorMessage));

            var message = new ContactMessage
            {
                FullName = dto.FullName.Trim(),
                Email = dto.Email.Trim(),
                Phone = Clean(dto.Phone),
                Subject = Clean(dto.Subject),
                Message = dto.Message.Trim(),
                CreationDate = DateTime.UtcNow
            };
            await unitOfWork.ContactMessages.AddAsync(message);
            await unitOfWork.CompleteAsync();
            return ServiceResult<int>.Success(message.Id);
        }

        public async Task<ServiceResultWithHeader<List<QuoteListItemDto>>> GetQuotes(QuoteFilterDto filter)
        {
            var query = unitOfWork.QuoteRequests.FindAllQueryable(q => true).AsNoTracking();
            if (filter.Status != null)
                query = query.Where(q => q.Status == filter.Status);
            var search = filter.Search?.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(q => q.FullName.ToLower().Contains(search) || q.Email.ToLower().Contains(search)
                                         || (q.Company != null && q.Company.ToLower().Contains(search)));

            var page = await PagedList<QuoteListItemDto>.CreateAsync(
                query.OrderByDescending(q => q.CreationDate).Select(q => new QuoteListItemDto
                {
                    Id = q.Id,
                    FullName = q.FullName,
                    Email = q.Email,
                    Company = q.Company,
                    Country = q.Country,
                    Status = q.Status,
                    ItemCount = q.Items.Count,
                    CreationDate = q.CreationDate
                }),
                filter.PageNumber, Math.Clamp(filter.PageSize, 1, 100));
            return PagedResult.From(page);
        }

        public async Task<ServiceResult<QuoteDetailDto>> GetQuoteById(int id)
        {
            var quote = await unitOfWork.QuoteRequests.FindAllQueryable(q => q.Id == id).AsNoTracking()
                .Include(q => q.Items).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync();
            return quote == null
                ? ServiceResult<QuoteDetailDto>.Fail("Quote request not found")
                : ServiceResult<QuoteDetailDto>.Success(QuoteDetailDto.FromEntity(quote));
        }

        public async Task<ServiceResult<int>> UpdateQuote(UpdateQuoteDto dto, string? userId)
        {
            var validation = await updateQuoteValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return ServiceResult<int>.Fail(validation.Errors.Select(e => e.ErrorMessage));

            var quote = await unitOfWork.QuoteRequests.GetByIdAsync(dto.Id);
            if (quote == null)
                return ServiceResult<int>.Fail("Quote request not found");

            quote.Status = dto.Status;
            quote.AdminNote = Clean(dto.AdminNote);
            quote.ModifiedBy = userId;
            quote.ModifiedDate = DateTime.UtcNow;
            await unitOfWork.CompleteAsync();
            return ServiceResult<int>.Success(quote.Id);
        }

        public async Task<ServiceResultWithHeader<List<ContactMessageDto>>> GetMessages(ContactFilterDto filter)
        {
            var query = unitOfWork.ContactMessages.FindAllQueryable(m => filter.IsRead == null || m.IsRead == filter.IsRead).AsNoTracking();
            var page = await PagedList<ContactMessage>.CreateAsync(query.OrderByDescending(m => m.CreationDate),
                filter.PageNumber, Math.Clamp(filter.PageSize, 1, 100));
            var dtos = page.Select(ContactMessageDto.FromEntity).ToList();
            return PagedResult.From(new PagedList<ContactMessageDto>(dtos, page.CurrentPage, page.TotalCount, page.PageSize, page.StartFrom, page.EndTo));
        }

        public async Task<ServiceResult<bool>> SetMessageRead(int id, bool isRead, string? userId)
        {
            var message = await unitOfWork.ContactMessages.GetByIdAsync(id);
            if (message == null)
                return ServiceResult<bool>.Fail("Message not found");

            message.IsRead = isRead;
            message.ModifiedBy = userId;
            message.ModifiedDate = DateTime.UtcNow;
            await unitOfWork.CompleteAsync();
            return ServiceResult<bool>.Success(true);
        }

        private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
