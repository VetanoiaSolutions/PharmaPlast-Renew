using FluentValidation;
using Pharmaplast.Application.DTOs.Content;
using Pharmaplast.Application.Helpers;

namespace Pharmaplast.Application.Validations
{
    public class AddContentItemDtoValidator : AbstractValidator<AddContentItemDto>
    {
        public AddContentItemDtoValidator()
        {
            RuleFor(x => x.Section).NotEmpty().MaximumLength(60).Matches("^[a-z0-9]+(\\.[a-z0-9-]+)+$")
                .WithMessage("Section must look like \"page.section\" (lower-case)");
            RuleFor(x => x.Title).MaximumLength(300);
            RuleFor(x => x.ArTitle).MaximumLength(300);
            RuleFor(x => x.Subtitle).MaximumLength(1000);
            RuleFor(x => x.ArSubtitle).MaximumLength(1000);
            RuleFor(x => x.LinkText).MaximumLength(100);
            RuleFor(x => x.ArLinkText).MaximumLength(100);
            RuleFor(x => x.LinkUrl).MaximumLength(500).Must(UrlRules.IsSafeLink)
                .WithMessage("Link must start with https://, mailto:, tel: or / (a page of this site)");
            RuleFor(x => x.VideoUrl).MaximumLength(500).Must(UrlRules.IsSafeVideo)
                .WithMessage("Video must be a YouTube or Vimeo link, or an uploaded .mp4/.webm under /uploads/");
        }
    }

    public class EditContentItemDtoValidator : AbstractValidator<EditContentItemDto>
    {
        public EditContentItemDtoValidator()
        {
            Include(new AddContentItemDtoValidator());
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }

    public class AddPostDtoValidator : AbstractValidator<AddPostDto>
    {
        public AddPostDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
            RuleFor(x => x.ArTitle).MaximumLength(300);
            RuleFor(x => x.Kind).IsInEnum();
            RuleFor(x => x.Excerpt).MaximumLength(1000);
            RuleFor(x => x.ArExcerpt).MaximumLength(1000);
            RuleFor(x => x.Slug!).MaximumLength(250)
                .Must(s => SlugHelper.IsValid(s.Trim().ToLowerInvariant()))
                .WithMessage("Slug may contain only letters, digits and single dashes")
                .When(x => !string.IsNullOrWhiteSpace(x.Slug));
        }
    }

    public class EditPostDtoValidator : AbstractValidator<EditPostDto>
    {
        public EditPostDtoValidator()
        {
            Include(new AddPostDtoValidator());
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }
}
