using FluentValidation;
using Movie.Application.Dtos.Movies;
using Movie.Application.Interfaces.Persistence;

namespace Movie.Application.Validators.Movies
{
    public class UpdateMovieDtoValidator : AbstractValidator<UpdateMovieDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateMovieDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(updateMovieDto => updateMovieDto.Id)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(updateMovieDto => updateMovieDto.Title)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(updateMovieDto => updateMovieDto)
                .MustAsync(async (updateMovieDto, cancellationToken) =>
                {
                    var exists = await _unitOfWork.MovieRepository.ExistsByTitleAsync(updateMovieDto.Id, updateMovieDto.Title, cancellationToken);
                    return !exists;
                })
                .WithMessage("Title must be unique.");

            // Den äldsta kända bevarade filmen är Roundhay Garden Scene, som spelades in 1888
            // av den franske uppfinnaren Louis Le Prince.
            RuleFor(updateMovieDto => updateMovieDto.Year)
                .GreaterThanOrEqualTo(1888)
                .WithMessage("{PropertyName} must be greater than or equal to 1888.");

            RuleFor(updateMovieDto => updateMovieDto.Duration)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");
        }
    }
}
