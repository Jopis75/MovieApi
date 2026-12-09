using FluentValidation;
using Movie.Application.Dtos.Movies;

namespace Movie.Application.Validators.Movies
{
    public class UpdateMovieYearDtoValidator : AbstractValidator<UpdateMovieYearDto>
    {
        public UpdateMovieYearDtoValidator()
        {
            RuleFor(updateMovieYearDto => updateMovieYearDto.Id)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            // Den äldsta kända bevarade filmen är Roundhay Garden Scene, som spelades in 1888
            // av den franske uppfinnaren Louis Le Prince.
            RuleFor(updateMovieYearDto => updateMovieYearDto.Year)
                .GreaterThanOrEqualTo(1888)
                .WithMessage("{PropertyName} must be greater than or equal to 1888.");
        }
    }
}
