using FluentValidation;
using Movie.Application.Dtos.Reviews;
using Movie.Application.Interfaces.Persistence;

namespace Movie.Application.Validators.Reviews
{
    public class CreateReviewDtoValidator : AbstractValidator<CreateReviewDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateReviewDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(createReviewDto => createReviewDto.ReviewerName)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(createReviewDto => createReviewDto.Comment)
                .NotNull()
                .NotEmpty()
                .WithMessage("{PropertyName} is required.");

            RuleFor(createReviewDto => createReviewDto.Rating)
                .InclusiveBetween(1, 5)
                .WithMessage("{PropertyName} must be between 1 and 5.");

            RuleFor(createReviewDto => createReviewDto.MovieId)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(createReviewDto => createReviewDto.MovieId)
                .MustAsync(async (movieId, cancellationToken) =>
                {
                    var movie = await _unitOfWork.MovieRepository.ReadByIdAsync(movieId, cancellationToken);
                    var count = await _unitOfWork.ReviewRepository.CountByMovieIdAsync(movieId, cancellationToken);

                    if (movie.Year < DateTime.Now.Year - 20)
                    {
                        return count < 5;
                    }
                    else
                    {
                        return count < 10;
                    }
                })
                .WithMessage(createReviewDto => "Invalid value for {PropertyName}. A movie can have a maximum of 5 reviews if it is older than 20 years; otherwise, it may have a maximum of 10 reviews.");
        }
    }
}
