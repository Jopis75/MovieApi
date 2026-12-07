using FluentValidation;
using Movie.Application.Dtos.Reviews;

namespace Movie.Application.Validators.Reviews
{
    public class UpdateReviewDtoValidator : AbstractValidator<UpdateReviewDto>
    {
        public UpdateReviewDtoValidator()
        {
            RuleFor(updateReviewDto => updateReviewDto.Id)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(updateReviewDto => updateReviewDto.ReviewerName)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(updateReviewDto => updateReviewDto.Comment)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(updateReviewDto => updateReviewDto.Rating)
                .InclusiveBetween(1, 5)
                .WithMessage("{PropertyName} must be between 1 and 5.");
        }
    }
}
