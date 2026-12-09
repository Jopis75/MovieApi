using Moq;
using Movie.Application.Dtos.Movies;
using Movie.Application.Interfaces.Persistence;
using Movie.Application.Validators.Movies;

namespace Movie.Tests.Validators.Movies
{
    public class CreateMovieWithMovieDetailsAndGenresDtoValidatorTests
    {
        [Fact]
        public async Task ValidateAsync_ValidCreateMovieWithMovieDetailsAndGenresDto_ReturnsTrue()
        {
            // Arrange.
            var createMovieWithMovieDetailsAndGenresDto = new CreateMovieWithMovieDetailsAndGenresDto
            {
                Title = "Napoleon",
                Year = 2023,
                Duration = 158,
                Budget = 200000000.0M,
                Synopsis = "A historical drama about the life of Napoleon Bonaparte.",
                Language = "English",
                GenreIds = [1, 2]
            };

            var movieRepositoryMock = new Mock<IMovieRepository>();
            movieRepositoryMock.Setup(movieRepository => movieRepository.ExistsByTitleAsync(createMovieWithMovieDetailsAndGenresDto.Title, CancellationToken.None)).ReturnsAsync(false);

            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.MovieRepository).Returns(movieRepositoryMock.Object);

            var createMovieWithMovieDetailsAndGenresDtoValidator = new CreateMovieWithMovieDetailsAndGenresDtoValidator(unitOfWorkMock.Object);

            // Act.
            var validationResult = await createMovieWithMovieDetailsAndGenresDtoValidator.ValidateAsync(createMovieWithMovieDetailsAndGenresDto, CancellationToken.None);

            // Assert.
            Assert.True(validationResult.IsValid);
            Assert.Empty(validationResult.Errors);
        }

        [Fact]
        public async Task ValidateAsync_InvalidCreateMovieWithMovieDetailsAndGenresDto_ReturnsFalse()
        {
            // Arrange.
            var createMovieWithMovieDetailsAndGenresDto = new CreateMovieWithMovieDetailsAndGenresDto
            {
                Title = "Napoleon",
                Year = 0,
                Duration = 0,
                Budget = 0.0M,
                Synopsis = string.Empty,
                Language = string.Empty,
                GenreIds = [0, 0]
            };

            var movieRepositoryMock = new Mock<IMovieRepository>();
            movieRepositoryMock.Setup(movieRepository => movieRepository.ExistsByTitleAsync(createMovieWithMovieDetailsAndGenresDto.Title, CancellationToken.None)).ReturnsAsync(false);

            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.MovieRepository).Returns(movieRepositoryMock.Object);

            var createMovieWithMovieDetailsAndGenresDtoValidator = new CreateMovieWithMovieDetailsAndGenresDtoValidator(unitOfWorkMock.Object);

            // Act.
            var validationResult = await createMovieWithMovieDetailsAndGenresDtoValidator.ValidateAsync(createMovieWithMovieDetailsAndGenresDto, CancellationToken.None);

            // Assert.
            Assert.False(validationResult.IsValid);
            Assert.Equal(7, validationResult.Errors.Count);
        }
    }
}
