using FluentValidation;
using Movie.Application.Dtos.Genres;
using Movie.Application.Interfaces.Persistence;

namespace Movie.Application.Validators.Genres
{
    public class CreateGenreWithMovieDtoValidator : AbstractValidator<CreateGenreWithMovieDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateGenreWithMovieDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(createGenreWithMovieDto => createGenreWithMovieDto.Name)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(createGenreWithMovieDto => createGenreWithMovieDto.Name)
                .MustAsync(async (name, cancellationToken) =>
                {
                    var exists = await _unitOfWork.GenreRepository.ExistsByNameAsync(name, cancellationToken);
                    return !exists;
                })
                .WithMessage("{PropertyName} must be unique.");

            RuleFor(createGenreWithMovieDto => createGenreWithMovieDto.MovieId)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");
        }
    }
}
