using Pharmaplast.Application.DTOs.Media;
using Pharmaplast.Domain.Entities.ContentEntities;
using Pharmaplast.Domain.Enums;

namespace Pharmaplast.Application.DTOs.Content
{
    // ── Content items ──────────────────────────────────────────────────────────────

    /// <summary>Public: one block of a page section.</summary>
    public class ContentItemDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? ArTitle { get; set; }
        public string? Subtitle { get; set; }
        public string? ArSubtitle { get; set; }
        public string? Body { get; set; }
        public string? ArBody { get; set; }
        public string? ImageUrl { get; set; }
        public string? ThumbUrl { get; set; }
        public string? VideoUrl { get; set; }
        public string? LinkUrl { get; set; }
        public string? LinkText { get; set; }
        public string? ArLinkText { get; set; }

        public static ContentItemDto FromEntity(ContentItem e, Func<string, string> url) => new()
        {
            Id = e.Id,
            Title = e.Title, ArTitle = e.ArTitle,
            Subtitle = e.Subtitle, ArSubtitle = e.ArSubtitle,
            Body = e.Body, ArBody = e.ArBody,
            ImageUrl = e.Image == null ? null : url(e.Image.StoragePath),
            ThumbUrl = e.Image == null ? null : url(e.Image.ThumbPath ?? e.Image.StoragePath),
            VideoUrl = e.VideoUrl,
            LinkUrl = e.LinkUrl, LinkText = e.LinkText, ArLinkText = e.ArLinkText
        };
    }

    /// <summary>Admin: everything, including hidden items.</summary>
    public class AdminContentItemDto : ContentItemDto
    {
        public string Section { get; set; } = null!;
        public int? ImageId { get; set; }
        public MediaDto? Image { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }

    public class AddContentItemDto
    {
        public string Section { get; set; } = null!;
        public string? Title { get; set; }
        public string? ArTitle { get; set; }
        public string? Subtitle { get; set; }
        public string? ArSubtitle { get; set; }
        public string? Body { get; set; }
        public string? ArBody { get; set; }
        public int? ImageId { get; set; }
        public string? VideoUrl { get; set; }
        public string? LinkUrl { get; set; }
        public string? LinkText { get; set; }
        public string? ArLinkText { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class EditContentItemDto : AddContentItemDto
    {
        public int Id { get; set; }
    }

    /// <summary>New order of a section: item ids, first to last.</summary>
    public class ReorderContentDto
    {
        public string Section { get; set; } = null!;
        public List<int> Ids { get; set; } = new();
    }

    // ── Posts ──────────────────────────────────────────────────────────────────────

    public class PostCardDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? ArTitle { get; set; }
        public string Slug { get; set; } = null!;
        public PostKind Kind { get; set; }
        public string? Excerpt { get; set; }
        public string? ArExcerpt { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime PublishedAt { get; set; }
    }

    public class PostDetailDto : PostCardDto
    {
        public string? Body { get; set; }
        public string? ArBody { get; set; }
    }

    public class PublicPostFilterDto
    {
        public PostKind? Kind { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }

    public class AdminPostDto : PostDetailDto
    {
        public int? ImageId { get; set; }
        public MediaDto? Image { get; set; }
        public bool IsActive { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }

    public class AddPostDto
    {
        public string Title { get; set; } = null!;
        public string? ArTitle { get; set; }
        /// <summary>Optional: generated from Title when empty.</summary>
        public string? Slug { get; set; }
        public PostKind Kind { get; set; }
        public string? Excerpt { get; set; }
        public string? ArExcerpt { get; set; }
        public string? Body { get; set; }
        public string? ArBody { get; set; }
        public int? ImageId { get; set; }
        public DateTime? PublishedAt { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class EditPostDto : AddPostDto
    {
        public int Id { get; set; }
    }

    public class AdminPostFilterDto
    {
        public PostKind? Kind { get; set; }
        public string? Search { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }
}
