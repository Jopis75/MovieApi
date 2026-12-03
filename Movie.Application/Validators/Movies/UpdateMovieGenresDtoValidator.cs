using FluentValidation;
using Movie.Application.Dtos.Movies;

namespace Movie.Application.Validators.Movies
{
    public class UpdateMovieGenresDtoValidator : AbstractValidator<UpdateMovieGenresDto>
    {
        public UpdateMovieGenresDtoValidator()
        {
            RuleFor(updateMovieGenresDto => updateMovieGenresDto.Id)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            RuleForEach(updateMovieGenresDto => updateMovieGenresDto.GenreIds)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");
        }
    }
}
