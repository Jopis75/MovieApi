using Moq;
using Movie.Application.Dtos.Movies;
using Movie.Application.Interfaces.Persistence;
using Movie.Application.Validators.Movies;

namespace Movie.Tests.Validators.Movies
{
    public class UpdateMovieWithMovieDetailsDtoValidatorTests
    {
        [Fact]
        public async Task ValidateAsync_ValidUpdateMovieWithMovieDetailsDto_ReturnsTrue()
        {
            // Arrange.
            var updateMovieWithMovieDetailsDto = new UpdateMovieWithMovieDetailsDto
            {
                Id = 1,
                Title = "Napoleon",
                Year = 2023,
                Duration = 158,
                Budget = 200000000.0M,
                Synopsis = "A historical drama about the life of Napoleon Bonaparte.",
                Language = "English",
                MovieDetailsId = 1
            };

            var movieRepositoryMock = new Mock<IMovieRepository>();
            movieRepositoryMock.Setup(movieRepository => movieRepository.ExistsByTitleAsync(updateMovieWithMovieDetailsDto.Title, CancellationToken.None)).ReturnsAsync(false);

            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.MovieRepository).Returns(movieRepositoryMock.Object);

            var updateMovieWithMovieDetailsDtoValidator = new UpdateMovieWithMovieDetailsDtoValidator(unitOfWorkMock.Object);

            // Act.
            var validationResult = await updateMovieWithMovieDetailsDtoValidator.ValidateAsync(updateMovieWithMovieDetailsDto, CancellationToken.None);

            // Assert.
            Assert.True(validationResult.IsValid);
            Assert.Empty(validationResult.Errors);
        }

        [Fact]
        public async Task ValidateAsync_InvalidUpdateMovieWithMovieDetailsDto_ReturnsFalse()
        {
            // Arrange.
            var updateMovieWithMovieDetailsDto = new UpdateMovieWithMovieDetailsDto
            {
                Id = 0,
                Title = "Napoleon",
                Year = 0,
                Duration = 0,
                Budget = 0.0M,
                Synopsis = string.Empty,
                Language = string.Empty,
                MovieDetailsId = 0
            };

            var movieRepositoryMock = new Mock<IMovieRepository>();
            movieRepositoryMock.Setup(movieRepository => movieRepository.ExistsByTitleAsync(updateMovieWithMovieDetailsDto.Title, CancellationToken.None)).ReturnsAsync(false);

            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.MovieRepository).Returns(movieRepositoryMock.Object);

            var updateMovieWithMovieDetailsDtoValidator = new UpdateMovieWithMovieDetailsDtoValidator(unitOfWorkMock.Object);

            // Act.
            var validationResult = await updateMovieWithMovieDetailsDtoValidator.ValidateAsync(updateMovieWithMovieDetailsDto, CancellationToken.None);

            // Assert.
            Assert.False(validationResult.IsValid);
            Assert.Equal(7, validationResult.Errors.Count);
        }
    }
}
