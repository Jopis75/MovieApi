using FluentValidation;
using Movie.Application.Dtos.Actors;
using Movie.Application.Interfaces.Persistence;

namespace Movie.Application.Validators.Actors
{
    public class CreateActorDtoValidator : AbstractValidator<CreateActorDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateActorDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(createActorDto => createActorDto.Name)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(createActorDto => createActorDto.Name)
                .MustAsync(async (name, cancellationToken) =>
                {
                    var exists = await _unitOfWork.ActorRepository.ExistsByNameAsync(name, cancellationToken);
                    return !exists;
                })
                .WithMessage("{PropertyName} must be unique.");

            RuleFor(createActorDto => createActorDto.BirthYear)
                .GreaterThanOrEqualTo(DateTime.MinValue.Year)
                .WithMessage("{PropertyName}" + $" must be greater than or equal to {DateTime.MinValue.Year}.")
                .LessThanOrEqualTo(DateTime.Now.Year)
                .WithMessage("{PropertyName}" + $" must be less than or equal to {DateTime.Now.Year}.");
        }
    }
}
