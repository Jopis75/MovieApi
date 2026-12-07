using FluentValidation;
using Movie.Application.Dtos.Movies;
using Movie.Application.Interfaces.Persistence;

namespace Movie.Application.Validators.Movies
{
    public class CreateMovieWithMovieDetailsDtoValidator : AbstractValidator<CreateMovieWithMovieDetailsDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateMovieWithMovieDetailsDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(createMovieWithMovieDetailsDto => createMovieWithMovieDetailsDto.Title)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(createMovieWithMovieDetailsDto => createMovieWithMovieDetailsDto.Title)
                .MustAsync(async (title, cancellationToken) =>
                {
                    var exists = await _unitOfWork.MovieRepository.ExistsByTitleAsync(title, cancellationToken);
                    return !exists;
                })
                .WithMessage("{PropertyName} must be unique.");

            // Den äldsta kända bevarade filmen är Roundhay Garden Scene, som spelades in 1888
            // av den franske uppfinnaren Louis Le Prince.
            RuleFor(createMovieWithMovieDetailsDto => createMovieWithMovieDetailsDto.Year)
                .GreaterThanOrEqualTo(1888)
                .WithMessage("{PropertyName} must be greater than or equal to 1888.");

            RuleFor(createMovieWithMovieDetailsDto => createMovieWithMovieDetailsDto.Duration)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(createMovieWithMovieDetailsDto => createMovieWithMovieDetailsDto.Synopsis)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(createMovieWithMovieDetailsDto => createMovieWithMovieDetailsDto.Language)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(createMovieWithMovieDetailsDto => createMovieWithMovieDetailsDto.Budget)
                .GreaterThan(0.0M)
                .WithMessage("{PropertyName} must be greater than 0.0.");
        }
    }
}
