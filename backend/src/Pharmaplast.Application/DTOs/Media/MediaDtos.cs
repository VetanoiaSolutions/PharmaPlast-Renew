using Pharmaplast.Domain.Entities.MediaEntities;

namespace Pharmaplast.Application.DTOs.Media
{
    public class MediaDto
    {
        public int Id { get; set; }
        public string Url { get; set; } = null!;
        public string ThumbUrl { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public string? AltText { get; set; }
        public string? ArAltText { get; set; }
        public int? Width { get; set; }
        public int? Height { get; set; }
        public long SizeBytes { get; set; }

        /// <summary>url = storage.GetPublicUrl (passed in so the DTO stays free of services).</summary>
        public static MediaDto FromEntity(MediaFile e, Func<string, string> url) => new()
        {
            Id = e.Id,
            Url = url(e.StoragePath),
            ThumbUrl = url(e.ThumbPath ?? e.StoragePath),
            FileName = e.FileName,
            AltText = e.AltText,
            ArAltText = e.ArAltText,
            Width = e.Width,
            Height = e.Height,
            SizeBytes = e.SizeBytes
        };
    }

    public class EditMediaDto
    {
        public int Id { get; set; }
        public string? AltText { get; set; }
        public string? ArAltText { get; set; }
    }

    public class MediaFilterDto
    {
        public string? Search { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 48;
    }
}
