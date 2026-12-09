using FluentValidation;
using Movie.Application.Dtos.MovieDetails;

namespace Movie.Application.Validators.MovieDetails
{
    public class UpdateMovieDetailsSynopsisDtoValidator : AbstractValidator<UpdateMovieDetailsSynopsisDto>
    {
        public UpdateMovieDetailsSynopsisDtoValidator()
        {
            RuleFor(updateMovieDetailsSynopsisDto => updateMovieDetailsSynopsisDto.Id)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(updateMovieDetailsSynopsisDto => updateMovieDetailsSynopsisDto.Synopsis)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");
        }
    }
}
