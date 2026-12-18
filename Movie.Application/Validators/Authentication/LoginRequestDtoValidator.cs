using FluentValidation;
using Movie.Application.Dtos.Identity;

namespace Movie.Application.Validators.Authentication
{
    public class LoginRequestDtoValidator : AbstractValidator<LoginRequestDto>
    {
        public LoginRequestDtoValidator()
        {
            RuleFor(loginRequestDto => loginRequestDto.UserName)
                .NotNull()
                .NotEmpty();

            RuleFor(loginRequestDto => loginRequestDto.Password)
                .NotNull()
                .NotEmpty()
                .MinimumLength(16);
        }
    }
}
