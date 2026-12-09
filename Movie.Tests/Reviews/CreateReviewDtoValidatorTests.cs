using Moq;
using Movie.Application.Dtos.Reviews;
using Movie.Application.Interfaces.Persistence;
using Movie.Application.Validators.Reviews;

namespace Movie.Tests.Reviews
{
    public class CreateReviewDtoValidatorTests
    {
        [Fact]
        public async Task ValidateAsync_ValidCreateReviewDto_Movie_Year_2000_ReturnsTrue()
        {
            // Arrange.
            var createReviewDto = new CreateReviewDto
            {
                MovieId = 1,
                ReviewerName = "John Doe",
                Comment = "Great movie!",
                Rating = 5
            };

            var movieRepositoryMock = new Mock<IMovieRepository>();
            movieRepositoryMock.Setup(movieRepository => movieRepository.ReadByIdAsync(createReviewDto.MovieId, CancellationToken.None)).ReturnsAsync(new Movie.Domain.Entities.Movie
            {
                Id = createReviewDto.MovieId,
                Title = "Gladiator",
                Year = 2000,
                Duration = 155
            });

            var reviewRepositoryMock = new Mock<IReviewRepository>();
            reviewRepositoryMock.Setup(reviewRepository => reviewRepository.CountByMovieIdAsync(createReviewDto.MovieId, CancellationToken.None)).ReturnsAsync(3);

            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.MovieRepository).Returns(movieRepositoryMock.Object);
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.ReviewRepository).Returns(reviewRepositoryMock.Object);

            var createReviewDtoValidator = new CreateReviewDtoValidator(unitOfWorkMock.Object);

            // Act.
            var validationResult = await createReviewDtoValidator.ValidateAsync(createReviewDto, CancellationToken.None);

            // Assert.
            Assert.True(validationResult.IsValid);
            Assert.Empty(validationResult.Errors);
        }

        [Fact]
        public async Task ValidateAsync_ValidCreateReviewDto_Movie_Year_2020_ReturnsTrue()
        {
            // Arrange.
            var createReviewDto = new CreateReviewDto
            {
                MovieId = 1,
                ReviewerName = "John Doe",
                Comment = "Great movie!",
                Rating = 5
            };

            var movieRepositoryMock = new Mock<IMovieRepository>();
            movieRepositoryMock.Setup(movieRepository => movieRepository.ReadByIdAsync(createReviewDto.MovieId, CancellationToken.None)).ReturnsAsync(new Movie.Domain.Entities.Movie
            {
                Id = createReviewDto.MovieId,
                Title = "Nomadland",
                Year = 2020,
                Duration = 148
            });

            var reviewRepositoryMock = new Mock<IReviewRepository>();
            reviewRepositoryMock.Setup(reviewRepository => reviewRepository.CountByMovieIdAsync(createReviewDto.MovieId, CancellationToken.None)).ReturnsAsync(6);

            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.MovieRepository).Returns(movieRepositoryMock.Object);
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.ReviewRepository).Returns(reviewRepositoryMock.Object);

            var createReviewDtoValidator = new CreateReviewDtoValidator(unitOfWorkMock.Object);

            // Act.
            var validationResult = await createReviewDtoValidator.ValidateAsync(createReviewDto, CancellationToken.None);

            // Assert.
            Assert.True(validationResult.IsValid);
            Assert.Empty(validationResult.Errors);
        }

        [Fact]
        public async Task ValidateAsync_InvalidCreateReviewDto_Movie_Year_2000_ReturnsFalse()
        {
            // Arrange.
            var createReviewDto = new CreateReviewDto
            {
                MovieId = 1,
                ReviewerName = string.Empty,
                Comment = string.Empty,
                Rating = 6
            };

            var movieRepositoryMock = new Mock<IMovieRepository>();
            movieRepositoryMock.Setup(movieRepository => movieRepository.ReadByIdAsync(createReviewDto.MovieId, CancellationToken.None)).ReturnsAsync(new Movie.Domain.Entities.Movie
            {
                Id = createReviewDto.MovieId,
                Title = "Gladiator",
                Year = 2000,
                Duration = 155
            });

            var reviewRepositoryMock = new Mock<IReviewRepository>();
            reviewRepositoryMock.Setup(reviewRepository => reviewRepository.CountByMovieIdAsync(createReviewDto.MovieId, CancellationToken.None)).ReturnsAsync(5);

            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.MovieRepository).Returns(movieRepositoryMock.Object);
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.ReviewRepository).Returns(reviewRepositoryMock.Object);

            var createReviewDtoValidator = new CreateReviewDtoValidator(unitOfWorkMock.Object);

            // Act.
            var validationResult = await createReviewDtoValidator.ValidateAsync(createReviewDto, CancellationToken.None);

            // Assert.
            Assert.False(validationResult.IsValid);
            Assert.Equal(4, validationResult.Errors.Count);
        }

        [Fact]
        public async Task InvalidateAsync_ValidCreateReviewDto_Movie_Year_2020_ReturnsFalse()
        {
            // Arrange.
            var createReviewDto = new CreateReviewDto
            {
                MovieId = 1,
                ReviewerName = string.Empty,
                Comment = string.Empty,
                Rating = 6
            };

            var movieRepositoryMock = new Mock<IMovieRepository>();
            movieRepositoryMock.Setup(movieRepository => movieRepository.ReadByIdAsync(createReviewDto.MovieId, CancellationToken.None)).ReturnsAsync(new Movie.Domain.Entities.Movie
            {
                Id = createReviewDto.MovieId,
                Title = "Nomadland",
                Year = 2020,
                Duration = 148
            });

            var reviewRepositoryMock = new Mock<IReviewRepository>();
            reviewRepositoryMock.Setup(reviewRepository => reviewRepository.CountByMovieIdAsync(createReviewDto.MovieId, CancellationToken.None)).ReturnsAsync(10);

            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.MovieRepository).Returns(movieRepositoryMock.Object);
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.ReviewRepository).Returns(reviewRepositoryMock.Object);

            var createReviewDtoValidator = new CreateReviewDtoValidator(unitOfWorkMock.Object);

            // Act.
            var validationResult = await createReviewDtoValidator.ValidateAsync(createReviewDto, CancellationToken.None);

            // Assert.
            Assert.False(validationResult.IsValid);
            Assert.Equal(4, validationResult.Errors.Count);
        }
    }
}
