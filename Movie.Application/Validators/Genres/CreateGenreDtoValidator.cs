using FluentValidation;
using Movie.Application.Dtos.Genres;

namespace Movie.Application.Validators.Genres
{
    public class CreateGenreDtoValidator : AbstractValidator<CreateGenreDto>
    {
        public CreateGenreDtoValidator()
        {
            RuleFor(createGenreDto => createGenreDto.Name)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");
        }
    }
}
