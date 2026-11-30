using Pharmaplast.Domain.Entities.InquiryEntities;
using Pharmaplast.Domain.Enums;

namespace Pharmaplast.Application.DTOs.Inquiry
{
    // ── Public input ───────────────────────────────────────────────────────────────
    public class QuoteItemInputDto
    {
        public int ProductId { get; set; }
        public int? Quantity { get; set; }
        public string? Note { get; set; }
    }

    public class SubmitQuoteDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Company { get; set; }
        public string? Country { get; set; }
        public string? Message { get; set; }
        public List<QuoteItemInputDto> Items { get; set; } = new();
        /// <summary>Honeypot: hidden field people never fill. Bots do; the request is then silently dropped.</summary>
        public string? Website { get; set; }
    }

    public class SubmitContactDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Subject { get; set; }
        public string Message { get; set; } = null!;
        /// <summary>Honeypot, see SubmitQuoteDto.Website.</summary>
        public string? Website { get; set; }
    }

    // ── Admin ──────────────────────────────────────────────────────────────────────
    public class QuoteListItemDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Company { get; set; }
        public string? Country { get; set; }
        public QuoteStatus Status { get; set; }
        public int ItemCount { get; set; }
        public DateTime CreationDate { get; set; }
    }

    public class QuoteItemDto
    {
        public int? ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? ProductSlug { get; set; }
        public int? Quantity { get; set; }
        public string? Note { get; set; }
    }

    public class QuoteDetailDto : QuoteListItemDto
    {
        public string? Phone { get; set; }
        public string? Message { get; set; }
        public string? AdminNote { get; set; }
        public List<QuoteItemDto> Items { get; set; } = new();
        public DateTime? ModifiedDate { get; set; }

        public static QuoteDetailDto FromEntity(QuoteRequest e) => new()
        {
            Id = e.Id,
            FullName = e.FullName,
            Email = e.Email,
            Phone = e.Phone,
            Company = e.Company,
            Country = e.Country,
            Message = e.Message,
            Status = e.Status,
            AdminNote = e.AdminNote,
            ItemCount = e.Items.Count,
            CreationDate = e.CreationDate,
            ModifiedDate = e.ModifiedDate,
            Items = e.Items.OrderBy(i => i.Id).Select(i => new QuoteItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                ProductSlug = i.Product?.Slug,
                Quantity = i.Quantity,
                Note = i.Note
            }).ToList()
        };
    }

    public class UpdateQuoteDto
    {
        public int Id { get; set; }
        public QuoteStatus Status { get; set; }
        public string? AdminNote { get; set; }
    }

    public class QuoteFilterDto
    {
        public QuoteStatus? Status { get; set; }
        public string? Search { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    public class ContactMessageDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Subject { get; set; }
        public string Message { get; set; } = null!;
        public bool IsRead { get; set; }
        public DateTime CreationDate { get; set; }

        public static ContactMessageDto FromEntity(ContactMessage e) => new()
        {
            Id = e.Id,
            FullName = e.FullName,
            Email = e.Email,
            Phone = e.Phone,
            Subject = e.Subject,
            Message = e.Message,
            IsRead = e.IsRead,
            CreationDate = e.CreationDate
        };
    }

    public class ContactFilterDto
    {
        public bool? IsRead { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }
}
