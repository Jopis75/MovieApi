using FluentValidation;
using Movie.Application.Dtos.Movies;

namespace Movie.Application.Validators.Movies
{
    public class UpdateMovieDurationDtoValidator : AbstractValidator<UpdateMovieDurationDto>
    {
        public UpdateMovieDurationDtoValidator()
        {
            RuleFor(updateMovieDurationDto => updateMovieDurationDto.Id)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(updateMovieDurationDto => updateMovieDurationDto.Duration)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");
        }
    }
}
