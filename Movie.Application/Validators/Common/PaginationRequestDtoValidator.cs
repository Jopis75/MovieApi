using FluentValidation;
using Movie.Application.Dtos.Common;

namespace Movie.Application.Validators.Common
{
    public class PaginationRequestDtoValidator : AbstractValidator<PaginationRequestDto>
    {
        public PaginationRequestDtoValidator()
        {
            RuleFor(paginatedRequestDto => paginatedRequestDto.PageIndex)
                .GreaterThanOrEqualTo(0)
                .WithMessage("{PropertyName} must be greater than or equal to 0.");

            RuleFor(paginatedRequestDto => paginatedRequestDto.PageSize)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(paginatedRequestDto => paginatedRequestDto.PageIndex)
                .LessThan(paginatedRequestDto => paginatedRequestDto.PageSize)
                .WithMessage("{PropertyName} must be less than {ComparisonProperty}.");
        }
    }
}
