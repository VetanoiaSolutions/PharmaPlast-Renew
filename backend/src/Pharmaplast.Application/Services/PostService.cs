using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Pharmaplast.Application.DTOs.Content;
using Pharmaplast.Application.DTOs.Media;
using Pharmaplast.Application.Helpers;
using Pharmaplast.Application.IServices;
using Pharmaplast.Application.Responses;
using Pharmaplast.Domain.Entities.ContentEntities;
using Pharmaplast.Domain.Helper;
using Pharmaplast.Domain.IRepository;
using Pharmaplast.Domain.IStorage;

namespace Pharmaplast.Application.Services
{
    /// <summary>Blogs and events. Public reads return only active posts whose date has come.</summary>
    public class PostService(
        IUnitOfWork unitOfWork,
        IFileStorage storage,
        IValidator<AddPostDto> addValidator,
        IValidator<EditPostDto> editValidator) : IPostService
    {
        public async Task<ServiceResultWithHeader<List<PostCardDto>>> GetPublishedPosts(PublicPostFilterDto filter)
        {
            var now = DateTime.UtcNow;
            var query = unitOfWork.Posts.FindAllQueryable(p => p.IsActive && p.PublishedAt <= now).AsNoTracking();
            if (filter.Kind != null) query = query.Where(p => p.Kind == filter.Kind);

            var page = await PagedList<PostCardDto>.CreateAsync(
                query.OrderByDescending(p => p.PublishedAt).Select(p => new PostCardDto
                {
                    Id = p.Id, Title = p.Title, ArTitle = p.ArTitle, Slug = p.Slug, Kind = p.Kind,
                    Excerpt = p.Excerpt, ArExcerpt = p.ArExcerpt, PublishedAt = p.PublishedAt,
                    ImageUrl = p.Image == null ? null : (p.Image.ThumbPath ?? p.Image.StoragePath)
                }),
                filter.PageNumber, Math.Clamp(filter.PageSize, 1, 48));
            foreach (var card in page) card.ImageUrl = card.ImageUrl == null ? null : storage.GetPublicUrl(card.ImageUrl);
            return PagedResult.From(page);
        }

        public async Task<ServiceResult<PostDetailDto>> GetPublishedPostBySlug(string slug)
        {
            var now = DateTime.UtcNow;
            var p = await unitOfWork.Posts.FindAsync(x => x.Slug == slug && x.IsActive && x.PublishedAt <= now, new[] { nameof(Post.Image) });
            if (p == null) return ServiceResult<PostDetailDto>.Fail("Post not found");
            return ServiceResult<PostDetailDto>.Success(new PostDetailDto
            {
                Id = p.Id, Title = p.Title, ArTitle = p.ArTitle, Slug = p.Slug, Kind = p.Kind, Excerpt = p.Excerpt, ArExcerpt = p.ArExcerpt,
                PublishedAt = p.PublishedAt, Body = p.Body, ArBody = p.ArBody,
                ImageUrl = p.Image == null ? null : storage.GetPublicUrl(p.Image.StoragePath)
            });
        }

        public async Task<ServiceResultWithHeader<List<AdminPostDto>>> GetPosts(AdminPostFilterDto filter)
        {
            var query = unitOfWork.Posts.FindAllQueryable(p => true, new[] { nameof(Post.Image) }).AsNoTracking();
            if (filter.Kind != null) query = query.Where(p => p.Kind == filter.Kind);
            var search = filter.Search?.Trim().ToLower();
            if (!string.IsNullOrEmpty(search)) query = query.Where(p => p.Title.ToLower().Contains(search) || p.Slug.Contains(search));

            var page = await PagedList<Post>.CreateAsync(query.OrderByDescending(p => p.PublishedAt), filter.PageNumber, Math.Clamp(filter.PageSize, 1, 100));
            var dtos = page.Select(p => ToAdmin(p, withBody: false)).ToList();
            return PagedResult.From(new PagedList<AdminPostDto>(dtos, page.CurrentPage, page.TotalCount, page.PageSize, page.StartFrom, page.EndTo));
        }

        public async Task<ServiceResult<AdminPostDto>> GetPostById(int id)
        {
            var p = await unitOfWork.Posts.FindAsync(x => x.Id == id, new[] { nameof(Post.Image) });
            return p == null ? ServiceResult<AdminPostDto>.Fail("Post not found") : ServiceResult<AdminPostDto>.Success(ToAdmin(p, withBody: true));
        }

        public async Task<ServiceResult<int>> AddPost(AddPostDto dto, string? userId)
        {
            var validation = await addValidator.ValidateAsync(dto);
            if (!validation.IsValid) return ServiceResult<int>.Fail(validation.Errors.Select(e => e.ErrorMessage));
            if (dto.ImageId != null && !await unitOfWork.MediaFiles.AnyAsync(m => m.Id == dto.ImageId)) return ServiceResult<int>.Fail("Image not found");

            var slug = await ResolveSlug(dto.Slug, dto.Title, null);
            if (slug == null) return ServiceResult<int>.Fail("This slug is already used by another post");

            var entity = new Post { Slug = slug, CreatedBy = userId, CreationDate = DateTime.UtcNow };
            Apply(entity, dto);
            await unitOfWork.Posts.AddAsync(entity);
            await unitOfWork.CompleteAsync();
            return ServiceResult<int>.Success(entity.Id);
        }

        public async Task<ServiceResult<int>> EditPost(EditPostDto dto, string? userId)
        {
            var validation = await editValidator.ValidateAsync(dto);
            if (!validation.IsValid) return ServiceResult<int>.Fail(validation.Errors.Select(e => e.ErrorMessage));
            var entity = await unitOfWork.Posts.GetByIdAsync(dto.Id);
            if (entity == null) return ServiceResult<int>.Fail("Post not found");
            if (dto.ImageId != null && !await unitOfWork.MediaFiles.AnyAsync(m => m.Id == dto.ImageId)) return ServiceResult<int>.Fail("Image not found");

            var slug = await ResolveSlug(dto.Slug, dto.Title, dto.Id);
            if (slug == null) return ServiceResult<int>.Fail("This slug is already used by another post");

            entity.Slug = slug;
            Apply(entity, dto);
            entity.ModifiedBy = userId;
            entity.ModifiedDate = DateTime.UtcNow;
            await unitOfWork.CompleteAsync();
            return ServiceResult<int>.Success(entity.Id);
        }

        public async Task<ServiceResult<bool>> DeletePost(int id)
        {
            var entity = await unitOfWork.Posts.GetByIdAsync(id);
            if (entity == null) return ServiceResult<bool>.Fail("Post not found");
            unitOfWork.Posts.Delete(entity);
            await unitOfWork.CompleteAsync();
            return ServiceResult<bool>.Success(true);
        }

        // ── helpers ────────────────────────────────────────────────────────────────
        private static string? Clean(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();

        private static void Apply(Post e, AddPostDto d)
        {
            e.Title = d.Title.Trim(); e.ArTitle = Clean(d.ArTitle);
            e.Kind = d.Kind;
            e.Excerpt = Clean(d.Excerpt); e.ArExcerpt = Clean(d.ArExcerpt);
            e.Body = Clean(d.Body); e.ArBody = Clean(d.ArBody);
            e.ImageId = d.ImageId;
            e.PublishedAt = d.PublishedAt.HasValue ? DateTime.SpecifyKind(d.PublishedAt.Value.ToUniversalTime(), DateTimeKind.Utc) : (e.Id == 0 ? DateTime.UtcNow : e.PublishedAt);
            e.IsActive = d.IsActive;
        }

        private AdminPostDto ToAdmin(Post p, bool withBody) => new()
        {
            Id = p.Id, Title = p.Title, ArTitle = p.ArTitle, Slug = p.Slug, Kind = p.Kind, Excerpt = p.Excerpt, ArExcerpt = p.ArExcerpt,
            PublishedAt = p.PublishedAt, Body = withBody ? p.Body : null, ArBody = withBody ? p.ArBody : null,
            ImageId = p.ImageId, Image = p.Image == null ? null : MediaDto.FromEntity(p.Image, storage.GetPublicUrl),
            ImageUrl = p.Image == null ? null : storage.GetPublicUrl(p.Image.ThumbPath ?? p.Image.StoragePath),
            IsActive = p.IsActive, ModifiedDate = p.ModifiedDate ?? p.CreationDate
        };

        private async Task<string?> ResolveSlug(string? requested, string title, int? selfId)
        {
            if (!string.IsNullOrWhiteSpace(requested))
            {
                var slug = requested.Trim().ToLowerInvariant();
                return await unitOfWork.Posts.AnyAsync(p => p.Slug == slug && p.Id != selfId) ? null : slug;
            }
            var baseSlug = SlugHelper.ToSlug(title);
            var candidate = baseSlug;
            for (var i = 2; await unitOfWork.Posts.AnyAsync(p => p.Slug == candidate && p.Id != selfId); i++) candidate = $"{baseSlug}-{i}";
            return candidate;
        }
    }
}
