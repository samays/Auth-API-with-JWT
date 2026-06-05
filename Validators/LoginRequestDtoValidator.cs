using DotNetKutuphaneler.DTOs;
using FluentValidation;

namespace DotNetKutuphaneler.Validators
{
    public class LoginRequestDtoValidator:AbstractValidator<LoginRequestDto>
    {
        public LoginRequestDtoValidator()
        {
            RuleFor(p => p.UserNameOrEmail).MinimumLength(3).WithMessage("Kullanıcı adı en az 3 karakter olmalıdır.");
        }
    }
}
