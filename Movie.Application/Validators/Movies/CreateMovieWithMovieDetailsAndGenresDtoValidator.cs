using FluentValidation;
using Movie.Application.Dtos.Movies;
using Movie.Application.Interfaces.Persistence;

namespace Movie.Application.Validators.Movies
{
    public class CreateMovieWithMovieDetailsAndGenresDtoValidator : AbstractValidator<CreateMovieWithMovieDetailsAndGenresDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateMovieWithMovieDetailsAndGenresDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(createMovieWithMovieDetailsAndGenresDto => createMovieWithMovieDetailsAndGenresDto.Title)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(createMovieWithMovieDetailsAndGenresDto => createMovieWithMovieDetailsAndGenresDto.Title)
                .MustAsync(async (title, cancellationToken) =>
                {
                    var exists =  await _unitOfWork.MovieRepository.ExistsByTitleAsync(title, cancellationToken);
                    return !exists;
                })
                .WithMessage("{PropertyName} must be unique.");

            // Den äldsta kända bevarade filmen är Roundhay Garden Scene, som spelades in 1888
            // av den franske uppfinnaren Louis Le Prince.
            RuleFor(createMovieWithMovieDetailsAndGenresDto => createMovieWithMovieDetailsAndGenresDto.Year)
                .GreaterThanOrEqualTo(1888)
                .WithMessage("{PropertyName} must be greater than or equal to 1888.");

            RuleFor(createMovieWithMovieDetailsAndGenresDto => createMovieWithMovieDetailsAndGenresDto.Duration)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(createMovieWithMovieDetailsAndGenresDto => createMovieWithMovieDetailsAndGenresDto.Synopsis)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(createMovieWithMovieDetailsAndGenresDto => createMovieWithMovieDetailsAndGenresDto.Language)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(createMovieWithMovieDetailsAndGenresDto => createMovieWithMovieDetailsAndGenresDto.Budget)
                .GreaterThan(0.0M)
                .WithMessage("{PropertyName} must be greater than 0.0.");

            RuleForEach(createMovieWithMovieDetailsAndGenresDto => createMovieWithMovieDetailsAndGenresDto.GenreIds)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");
        }
    }
}
