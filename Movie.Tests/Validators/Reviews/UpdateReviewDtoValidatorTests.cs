using Movie.Application.Dtos.Reviews;
using Movie.Application.Validators.Reviews;

namespace Movie.Tests.Validators.Reviews
{
    public class UpdateReviewDtoValidatorTests
    {
        [Fact]
        public void Validate_ValidUpdateReviewDto_ReturnsTrue()
        {
            // Arrange.
            var updateReviewDto = new UpdateReviewDto
            {
                Id = 1,
                ReviewerName = "John Doe",
                Comment = "Great movie!",
                Rating = 5
            };

            var updateReviewDtoValidator = new UpdateReviewDtoValidator();

            // Act.
            var validationResult = updateReviewDtoValidator.Validate(updateReviewDto);

            // Assert.
            Assert.True(validationResult.IsValid);
            Assert.Empty(validationResult.Errors);
        }

        [Fact]
        public void Invalidate_ValidUpdateReviewDto_ReturnsFalse()
        {
            // Arrange.
            var updateReviewDto = new UpdateReviewDto
            {
                Id = 0,
                ReviewerName = string.Empty,
                Comment = string.Empty,
                Rating = 6
            };

            var updateReviewDtoValidator = new UpdateReviewDtoValidator();

            // Act.
            var validationResult = updateReviewDtoValidator.Validate(updateReviewDto);

            // Assert.
            Assert.False(validationResult.IsValid);
            Assert.Equal(4, validationResult.Errors.Count);
        }
    }
}
