using FluentValidation;
using Pharmaplast.Application.DTOs.Auth;

// VALIDATION PATTERN: FluentValidation, one AbstractValidator<Dto> per input DTO, run by the service before any DB work.
namespace Pharmaplast.Application.Validations
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty();
            RuleFor(x => x.Password).NotEmpty();
        }
    }
}
