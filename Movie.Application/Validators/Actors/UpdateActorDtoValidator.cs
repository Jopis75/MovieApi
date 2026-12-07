using FluentValidation;
using Movie.Application.Dtos.Actors;
using Movie.Application.Interfaces.Persistence;

namespace Movie.Application.Validators.Actors
{
    public class UpdateActorDtoValidator : AbstractValidator<UpdateActorDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateActorDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(updateActorDto => updateActorDto.Id)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(updateActorDto => updateActorDto.Name)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(updateActorDto => updateActorDto.Name)
                .MustAsync(async (name, cancellationToken) =>
                {
                    var exists = await _unitOfWork.ActorRepository.ExistsByNameAsync(name, cancellationToken);
                    return !exists;
                })
                .WithMessage("{PropertyName} must be unique.");

            RuleFor(updateActorDto => updateActorDto.BirthYear)
                .GreaterThanOrEqualTo(DateTime.MinValue.Year)
                .WithMessage("{PropertyName}" + $" must be greater than or equal to {DateTime.MinValue.Year}.")
                .LessThanOrEqualTo(DateTime.Now.Year)
                .WithMessage("{PropertyName}" + $" must be less than or equal to {DateTime.Now.Year}.");
        }
    }
}
