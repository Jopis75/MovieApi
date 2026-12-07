using FluentValidation;
using Movie.Application.Dtos.Actors;
using Movie.Application.Enums;
using Movie.Application.Interfaces.Persistence;

namespace Movie.Application.Validators.Actors
{
    public class CreateActorWithMovieDtoValidator : AbstractValidator<CreateActorWithMovieDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateActorWithMovieDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(createActorWithMovieDto => createActorWithMovieDto.Name)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(createActorWithMovieDto => createActorWithMovieDto.Name)
                .MustAsync(async (name, cancellationToken) =>
                {
                    var exists = await _unitOfWork.ActorRepository.ExistsByNameAsync(name, cancellationToken);
                    return !exists;
                })
                .WithMessage("{PropertyName} must be unique.");

            RuleFor(createActorWithMovieDto => createActorWithMovieDto.BirthYear)
                .GreaterThanOrEqualTo(DateTime.MinValue.Year)
                .WithMessage("{PropertyName}" + $" must be greater than or equal to {DateTime.MinValue.Year}.")
                .LessThanOrEqualTo(DateTime.Now.Year)
                .WithMessage("{PropertyName}" + $" must be less than or equal to {DateTime.Now.Year}.");

            RuleFor(createActorWithMovieDto => createActorWithMovieDto.MovieId)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(createActorWithMovieDto => createActorWithMovieDto.MovieId)
                .MustAsync(async (movieId, cancellationToken) =>
                {
                    var movie = await _unitOfWork.MovieRepository.ReadByIdDetailAsync(movieId, cancellationToken);

                    if (movie.MovieGenres.Any(movieGenre => movieGenre.Genre.Name.Equals(GenreType.Documentary.ToString())))
                    {
                        return movie.MovieActors.Count < 10 && movie.MovieDetails.Budget <= 10000000.0M;
                    }

                    return true;
                })
                .WithMessage(createActorWithMovieDto => "Invalid value for {PropertyName}. A Documentary movie can not have greater than 10 actors and have a budget greater than 10000000.0.");
        }
    }
}
