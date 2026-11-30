using System.ComponentModel.DataAnnotations;

namespace Pharmaplast.Domain.Entities.InquiryEntities
{
    /// <summary>A message sent from the public contact form (replaces Contact Form 7 + Flamingo).</summary>
    public class ContactMessage : BaseEntity
    {
        [Required, MaxLength(150)]
        public string FullName { get; set; } = null!;
        [Required, MaxLength(200)]
        public string Email { get; set; } = null!;
        [MaxLength(50)]
        public string? Phone { get; set; }
        [MaxLength(200)]
        public string? Subject { get; set; }
        [Required, MaxLength(4000)]
        public string Message { get; set; } = null!;
        public bool IsRead { get; set; }
    }
}
