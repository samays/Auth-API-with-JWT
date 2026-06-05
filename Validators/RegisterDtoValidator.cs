using DotNetKutuphaneler.DTOs;
using FluentValidation;

namespace DotNetKutuphaneler.Validators
{
    public class RegisterDtoValidator:AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(p => p.Firstname).NotEmpty().WithMessage("Ad alanı boş olamaz");
            RuleFor(p => p.Firstname).MinimumLength(3).WithMessage("en az 3 karakter olmalıdır.");
        }
    }
}
