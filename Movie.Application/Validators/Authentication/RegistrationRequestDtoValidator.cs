using FluentValidation;
using Movie.Application.Dtos.Identity;

namespace Movie.Application.Validators.Authentication
{
    public class RegistrationRequestDtoValidator : AbstractValidator<RegistrationRequestDto>
    {
        public RegistrationRequestDtoValidator()
        {
            RuleFor(registrationRequestDto => registrationRequestDto.UserName)
                .NotNull()
                .NotEmpty();

            RuleFor(registrationRequestDto => registrationRequestDto.Password)
                .NotNull()
                .NotEmpty()
                .MinimumLength(16);

            RuleFor(registrationRequestDto => registrationRequestDto.Email)
                .NotNull()
                .NotEmpty()
                .EmailAddress();

            RuleFor(registrationRequestDto => registrationRequestDto.FirstName)
                .NotNull()
                .NotEmpty();

            RuleFor(registrationRequestDto => registrationRequestDto.LastName)
                .NotNull()
                .NotEmpty();

            //RuleFor(registrationRequestDto => registrationRequestDto.Role)
            //    .NotNull()
            //    .NotEmpty();
        }
    }
}
