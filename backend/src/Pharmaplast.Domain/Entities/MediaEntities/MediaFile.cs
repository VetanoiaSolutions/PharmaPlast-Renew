using System.ComponentModel.DataAnnotations;

namespace Pharmaplast.Domain.Entities.MediaEntities
{
    /// <summary>
    /// An image stored by IFileStorage. Paths are RELATIVE to the storage root (e.g. "2025/06/espuma.png"),
    /// so the files can move to another disk or a cloud bucket without touching the database.
    /// </summary>
    public class MediaFile : BaseEntity
    {
        [Required, MaxLength(255)]
        public string FileName { get; set; } = null!;

        [Required, MaxLength(400)]
        public string StoragePath { get; set; } = null!;

        /// <summary>Smaller copy for lists and cards (null = use the original).</summary>
        [MaxLength(400)]
        public string? ThumbPath { get; set; }

        [Required, MaxLength(100)]
        public string ContentType { get; set; } = null!;

        public long SizeBytes { get; set; }
        public int? Width { get; set; }
        public int? Height { get; set; }

        [MaxLength(300)]
        public string? AltText { get; set; }
        [MaxLength(300)]
        public string? ArAltText { get; set; }

        /// <summary>attachment ID in the old WordPress database (import only).</summary>
        public long? LegacyWpId { get; set; }
    }
}
