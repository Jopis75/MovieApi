using Moq;
using Movie.Application.Dtos.Movies;
using Movie.Application.Interfaces.Persistence;
using Movie.Application.Validators.Movies;

namespace Movie.Tests.Validators.Movies
{
    public class CreateMovieWithMovieDetailsDtoValidatorTests
    {
        [Fact]
        public async Task ValidateAsync_ValidCreateMovieWithMovieDetailsDto_ReturnsTrue()
        {
            // Arrange.
            var createMovieWithMovieDetailsDto = new CreateMovieWithMovieDetailsDto
            {
                Title = "Napoleon",
                Year = 2023,
                Duration = 158,
                Budget = 200000000.0M,
                Synopsis = "A historical drama about the life of Napoleon Bonaparte.",
                Language = "English"
            };

            var movieRepositoryMock = new Mock<IMovieRepository>();
            movieRepositoryMock.Setup(movieRepository => movieRepository.ExistsByTitleAsync(createMovieWithMovieDetailsDto.Title, CancellationToken.None)).ReturnsAsync(false);

            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.MovieRepository).Returns(movieRepositoryMock.Object);

            var createMovieWithMovieDetailsDtoValidator = new CreateMovieWithMovieDetailsDtoValidator(unitOfWorkMock.Object);

            // Act.
            var validationResult = await createMovieWithMovieDetailsDtoValidator.ValidateAsync(createMovieWithMovieDetailsDto, CancellationToken.None);

            // Assert.
            Assert.True(validationResult.IsValid);
            Assert.Empty(validationResult.Errors);
        }

        [Fact]
        public async Task ValidateAsync_InvalidCreateMovieWithMovieDetailsDto_ReturnsFalse()
        {
            // Arrange.
            var createMovieWithMovieDetailsDto = new CreateMovieWithMovieDetailsDto
            {
                Title = "Napoleon",
                Year = 0,
                Duration = 0,
                Budget = 0.0M,
                Synopsis = string.Empty,
                Language = string.Empty
            };

            var movieRepositoryMock = new Mock<IMovieRepository>();
            movieRepositoryMock.Setup(movieRepository => movieRepository.ExistsByTitleAsync(createMovieWithMovieDetailsDto.Title, CancellationToken.None)).ReturnsAsync(false);

            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.MovieRepository).Returns(movieRepositoryMock.Object);

            var createMovieWithMovieDetailsDtoValidator = new CreateMovieWithMovieDetailsDtoValidator(unitOfWorkMock.Object);

            // Act.
            var validationResult = await createMovieWithMovieDetailsDtoValidator.ValidateAsync(createMovieWithMovieDetailsDto, CancellationToken.None);

            // Assert.
            Assert.False(validationResult.IsValid);
            Assert.Equal(5, validationResult.Errors.Count);
        }
    }
}
