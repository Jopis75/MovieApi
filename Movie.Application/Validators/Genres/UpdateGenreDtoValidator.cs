using FluentValidation;
using Movie.Application.Dtos.Genres;
using Movie.Application.Interfaces.Persistence;

namespace Movie.Application.Validators.Genres
{
    public class UpdateGenreDtoValidator : AbstractValidator<UpdateGenreDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateGenreDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(updateGenreDto => updateGenreDto.Id)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(updateGenreDto => updateGenreDto.Name)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(updateGenreDto => updateGenreDto)
                .MustAsync(async (updateGenreDto, cancellationToken) =>
                {
                    var exists = await _unitOfWork.GenreRepository.ExistsByNameAsync(updateGenreDto.Id, updateGenreDto.Name, cancellationToken);
                    return !exists;
                })
                .WithMessage("Name must be unique.");
        }
    }
}
