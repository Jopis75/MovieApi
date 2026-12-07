using FluentValidation;
using Movie.Application.Dtos.Actors;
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
                .WithMessage("{PropertyName}" + $" must be greater than or equal to {DateTime.MinValue.Year}.");

            RuleFor(createActorWithMovieDto => createActorWithMovieDto.MovieId)
                .GreaterThanOrEqualTo(DateTime.MinValue.Year)
                .WithMessage("{PropertyName}" + $" must be greater than or equal to {DateTime.MinValue.Year}.")
                .LessThanOrEqualTo(DateTime.Now.Year)
                .WithMessage("{PropertyName}" + $" must be less than or equal to {DateTime.Now.Year}.");
        }
    }
}
