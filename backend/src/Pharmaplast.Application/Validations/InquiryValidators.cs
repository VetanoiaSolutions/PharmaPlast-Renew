using FluentValidation;
using Pharmaplast.Application.DTOs.Inquiry;

namespace Pharmaplast.Application.Validations
{
    public class SubmitQuoteDtoValidator : AbstractValidator<SubmitQuoteDto>
    {
        public SubmitQuoteDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
            RuleFor(x => x.Phone).MaximumLength(50);
            RuleFor(x => x.Company).MaximumLength(200);
            RuleFor(x => x.Country).MaximumLength(100);
            RuleFor(x => x.Message).MaximumLength(4000);
            RuleFor(x => x.Items).NotEmpty().WithMessage("Add at least one product to your quote list");
            RuleFor(x => x.Items.Count).LessThanOrEqualTo(50).WithMessage("A quote request can hold at most 50 products");
            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.ProductId).GreaterThan(0);
                item.RuleFor(i => i.Quantity).InclusiveBetween(1, 10_000_000).When(i => i.Quantity != null);
                item.RuleFor(i => i.Note).MaximumLength(500);
            });
        }
    }

    public class SubmitContactDtoValidator : AbstractValidator<SubmitContactDto>
    {
        public SubmitContactDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
            RuleFor(x => x.Phone).MaximumLength(50);
            RuleFor(x => x.Subject).MaximumLength(200);
            RuleFor(x => x.Message).NotEmpty().MaximumLength(4000);
        }
    }

    public class UpdateQuoteDtoValidator : AbstractValidator<UpdateQuoteDto>
    {
        public UpdateQuoteDtoValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Status).IsInEnum();
            RuleFor(x => x.AdminNote).MaximumLength(4000);
        }
    }
}
