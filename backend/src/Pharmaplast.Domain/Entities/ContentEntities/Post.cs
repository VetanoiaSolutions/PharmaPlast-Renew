using System.ComponentModel.DataAnnotations;
using Pharmaplast.Domain.Entities.MediaEntities;
using Pharmaplast.Domain.Enums;

namespace Pharmaplast.Domain.Entities.ContentEntities
{
    /// <summary>A blog article or an event / news item. IsActive=false = draft (not public).</summary>
    public class Post : BaseEntity
    {
        [Required, MaxLength(300)] public string Title { get; set; } = null!;
        [MaxLength(300)] public string? ArTitle { get; set; }
        [Required, MaxLength(250)] public string Slug { get; set; } = null!;

        public PostKind Kind { get; set; } = PostKind.Blog;

        [MaxLength(1000)] public string? Excerpt { get; set; }
        [MaxLength(1000)] public string? ArExcerpt { get; set; }

        /// <summary>HTML (sanitised by the frontend).</summary>
        public string? Body { get; set; }
        public string? ArBody { get; set; }

        public int? ImageId { get; set; }
        public MediaFile? Image { get; set; }

        /// <summary>Date shown on the site (UTC).</summary>
        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;

        /// <summary>post ID in the old WordPress database (import only).</summary>
        public long? LegacyWpId { get; set; }
    }
}
