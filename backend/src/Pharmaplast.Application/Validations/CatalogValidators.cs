using FluentValidation;
using Pharmaplast.Application.DTOs.Category;
using Pharmaplast.Application.DTOs.Media;
using Pharmaplast.Application.DTOs.Product;
using Pharmaplast.Application.Helpers;

namespace Pharmaplast.Application.Validations
{
    public class AddCategoryDtoValidator : AbstractValidator<AddCategoryDto>
    {
        public AddCategoryDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.ArName).MaximumLength(200);
            RuleFor(x => x.Slug!).MaximumLength(200)
                .Must(s => SlugHelper.IsValid(s.Trim().ToLowerInvariant()))
                .WithMessage("Slug may contain only letters, digits and single dashes")
                .When(x => !string.IsNullOrWhiteSpace(x.Slug));
        }
    }

    public class EditCategoryDtoValidator : AbstractValidator<EditCategoryDto>
    {
        public EditCategoryDtoValidator()
        {
            Include(new AddCategoryDtoValidator());
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }

    public class SaveInfoSectionDtoValidator : AbstractValidator<SaveInfoSectionDto>
    {
        public SaveInfoSectionDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
            RuleFor(x => x.ArTitle).MaximumLength(150);
            RuleFor(x => x.Key).MaximumLength(60);
        }
    }

    public class AddProductDtoValidator : AbstractValidator<AddProductDto>
    {
        public AddProductDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(250);
            RuleFor(x => x.ArName).MaximumLength(250);
            RuleFor(x => x.Sku).MaximumLength(100);
            RuleFor(x => x.ShortDescription).MaximumLength(1000);
            RuleFor(x => x.ArShortDescription).MaximumLength(1000);
            RuleFor(x => x.Slug!).MaximumLength(250)
                .Must(s => SlugHelper.IsValid(s.Trim().ToLowerInvariant()))
                .WithMessage("Slug may contain only letters, digits and single dashes")
                .When(x => !string.IsNullOrWhiteSpace(x.Slug));
            RuleFor(x => x.CategoryIds).NotEmpty().WithMessage("Choose at least one category");
            RuleFor(x => x.GalleryImageIds.Count).LessThanOrEqualTo(30).WithMessage("A product can have at most 30 gallery images");
            RuleFor(x => x.Sections.Count).LessThanOrEqualTo(30).WithMessage("A product can have at most 30 sections");
            RuleForEach(x => x.Sections).SetValidator(new SaveInfoSectionDtoValidator());
        }
    }

    public class EditProductDtoValidator : AbstractValidator<EditProductDto>
    {
        public EditProductDtoValidator()
        {
            Include(new AddProductDtoValidator());
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }

    public class EditMediaDtoValidator : AbstractValidator<EditMediaDto>
    {
        public EditMediaDtoValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.AltText).MaximumLength(300);
            RuleFor(x => x.ArAltText).MaximumLength(300);
        }
    }
}
