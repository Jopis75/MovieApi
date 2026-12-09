using Moq;
using Movie.Application.Dtos.Movies;
using Movie.Application.Interfaces.Persistence;
using Movie.Application.Validators.Movies;

namespace Movie.Tests.Validators.Movies
{
    public class UpdateMovieDtoValidatorTests
    {
        [Fact]
        public async Task ValidateAsync_ValidUpdateMovieDto_ReturnsTrue()
        {
            // Arrange.
            var updateMovieDto = new UpdateMovieDto
            {
                Id = 1,
                Title = "Napoleon",
                Year = 2023,
                Duration = 158
            };

            var movieRepositoryMock = new Mock<IMovieRepository>();
            movieRepositoryMock.Setup(movieRepository => movieRepository.ExistsByTitleAsync(updateMovieDto.Title, CancellationToken.None)).ReturnsAsync(false);

            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.MovieRepository).Returns(movieRepositoryMock.Object);

            var updateMovieDtoValidator = new UpdateMovieDtoValidator(unitOfWorkMock.Object);

            // Act.
            var validationResult = await updateMovieDtoValidator.ValidateAsync(updateMovieDto, CancellationToken.None);

            // Assert.
            Assert.True(validationResult.IsValid);
            Assert.Empty(validationResult.Errors);
        }

        [Fact]
        public async Task ValidateAsync_InvalidUpdateMovieDto_ReturnsFalse()
        {
            // Arrange.
            var updateMovieDto = new UpdateMovieDto
            {
                Id = 0,
                Title = "Napoleon",
                Year = 1700,
                Duration = 0
            };

            var movieRepositoryMock = new Mock<IMovieRepository>();
            movieRepositoryMock.Setup(movieRepository => movieRepository.ExistsByTitleAsync(updateMovieDto.Title, CancellationToken.None)).ReturnsAsync(false);

            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.MovieRepository).Returns(movieRepositoryMock.Object);

            var updateMovieDtoValidator = new UpdateMovieDtoValidator(unitOfWorkMock.Object);

            // Act.
            var validationResult = await updateMovieDtoValidator.ValidateAsync(updateMovieDto, CancellationToken.None);

            // Assert.
            Assert.False(validationResult.IsValid);
            Assert.Equal(3, validationResult.Errors.Count);
        }
    }
}
