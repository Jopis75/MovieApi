using FluentValidation;
using Movie.Application.Dtos.MovieDetails;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Application.Validators.MovieDetails
{
    public class UpdateMovieDetailsBudgetDtoValidator : AbstractValidator<UpdateMovieDetailsBudgetDto>
    {
        public UpdateMovieDetailsBudgetDtoValidator()
        {
            RuleFor(updateMovieDetailsBudgetDto => updateMovieDetailsBudgetDto.Id)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(updateMovieDetailsBudgetDto => updateMovieDetailsBudgetDto.Budget)
                .GreaterThan(0.0M)
                .WithMessage("{PropertyName} must be greater than 0.0.");
        }
    }
}
