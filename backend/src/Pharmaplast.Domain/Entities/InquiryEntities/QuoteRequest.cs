using System.ComponentModel.DataAnnotations;
using Pharmaplast.Domain.Enums;

namespace Pharmaplast.Domain.Entities.InquiryEntities
{
    /// <summary>A visitor's request for a quotation on one or more products (replaces YITH Request a Quote).</summary>
    public class QuoteRequest : BaseEntity
    {
        [Required, MaxLength(150)]
        public string FullName { get; set; } = null!;
        [Required, MaxLength(200)]
        public string Email { get; set; } = null!;
        [MaxLength(50)]
        public string? Phone { get; set; }
        [MaxLength(200)]
        public string? Company { get; set; }
        [MaxLength(100)]
        public string? Country { get; set; }
        [MaxLength(4000)]
        public string? Message { get; set; }

        public QuoteStatus Status { get; set; } = QuoteStatus.New;

        /// <summary>Internal note written by staff in the admin.</summary>
        [MaxLength(4000)]
        public string? AdminNote { get; set; }

        public virtual ICollection<QuoteRequestItem> Items { get; set; } = new List<QuoteRequestItem>();
    }
}
