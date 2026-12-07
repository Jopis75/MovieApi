using FluentValidation;
using Movie.Application.Dtos.Genres;
using Movie.Application.Interfaces.Persistence;

namespace Movie.Application.Validators.Genres
{
    public class CreateGenreDtoValidator : AbstractValidator<CreateGenreDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        public CreateGenreDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(createGenreDto => createGenreDto.Name)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(createGenreDto => createGenreDto.Name)
                .MustAsync(async (name, cancellationToken) =>
                {
                    var exists = await _unitOfWork.GenreRepository.ExistsByNameAsync(name, cancellationToken);
                    return !exists;
                })
                .WithMessage("{PropertyName} must be unique.");
        }
    }
}
