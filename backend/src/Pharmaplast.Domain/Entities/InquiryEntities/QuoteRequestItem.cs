using System.ComponentModel.DataAnnotations;
using Pharmaplast.Domain.Entities.CatalogEntities;

namespace Pharmaplast.Domain.Entities.InquiryEntities
{
    public class QuoteRequestItem : BaseEntity
    {
        public int QuoteRequestId { get; set; }
        public QuoteRequest? QuoteRequest { get; set; }

        public int? ProductId { get; set; }
        public Product? Product { get; set; }

        /// <summary>Product name at the time of the request (kept even if the product is renamed or hidden later).</summary>
        [Required, MaxLength(250)]
        public string ProductName { get; set; } = null!;

        public int? Quantity { get; set; }
        [MaxLength(500)]
        public string? Note { get; set; }
    }
}
