using System.ComponentModel.DataAnnotations;
using Pharmaplast.Domain.Entities.MediaEntities;

namespace Pharmaplast.Domain.Entities.ContentEntities
{
    /// <summary>
    /// One editable block of a site page: a hero slide, a counter, a "best seller" tile, an About paragraph, a job opening...
    /// Items are grouped by Section ("home.hero", "about.sections", "careers.jobs") and shown in SortOrder.
    /// Which fields a section uses is described in the frontend's section registry (admin labels and help).
    /// </summary>
    public class ContentItem : BaseEntity
    {
        /// <summary>"page.section", lower-case: e.g. "home.hero".</summary>
        [Required, MaxLength(60)]
        public string Section { get; set; } = null!;

        [MaxLength(300)] public string? Title { get; set; }
        [MaxLength(300)] public string? ArTitle { get; set; }
        [MaxLength(1000)] public string? Subtitle { get; set; }
        [MaxLength(1000)] public string? ArSubtitle { get; set; }

        /// <summary>HTML (sanitised by the frontend).</summary>
        public string? Body { get; set; }
        public string? ArBody { get; set; }

        public int? ImageId { get; set; }
        public MediaFile? Image { get; set; }

        /// <summary>YouTube/Vimeo URL or an uploaded video ("/uploads/...mp4").</summary>
        [MaxLength(500)] public string? VideoUrl { get; set; }

        /// <summary>Absolute https URL, or a site path without language ("/product/x", "/contact").</summary>
        [MaxLength(500)] public string? LinkUrl { get; set; }
        [MaxLength(100)] public string? LinkText { get; set; }
        [MaxLength(100)] public string? ArLinkText { get; set; }

        public int SortOrder { get; set; }
    }
}
