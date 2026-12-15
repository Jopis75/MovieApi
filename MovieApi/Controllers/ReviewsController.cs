using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Reviews;
using Movie.Application.Services.Interfaces;
using System.Runtime.InteropServices;

namespace MovieApi.Controllers
{
    /// <summary>
    /// Provides HTTP endpoints for creating, retrieving, updating, and deleting movie reviews.
    /// Supports API versions 1.0 and 2.0.
    /// </summary>
    /// <param name="reviewService">
    /// Service used to perform review-related operations.
    /// </param>
    /// <param name="movieService">
    /// Service used to verify the existence of associated movies.
    /// </param>
    /// <param name="createReviewDtoValidator">
    /// Validator used to validate review creation requests.
    /// </param>
    /// <param name="updateReviewDtoValidator">
    /// Validator used to validate review update requests.
    /// </param>
    /// <param name="paginationRequestDtoValidator">
    /// Validator used to validate pagination parameters.
    /// </param>
    [Route("api/v{version:apiVersion}/[controller]")]
    [Asp.Versioning.ApiVersion("1.0")]
    [Asp.Versioning.ApiVersion("2.0")]
    [ApiController]
    public class ReviewsController(
        IReviewService reviewService,
        IMovieService movieService,
        IValidator<CreateReviewDto> createReviewDtoValidator,
        IValidator<UpdateReviewDto> updateReviewDtoValidator,
        IValidator<PaginationRequestDto> paginationRequestDtoValidator,
        ILogger<ReviewsController> logger) : ControllerBase
    {
        /// <summary>
        /// Creates a new review for an existing movie.
        /// </summary>
        /// <param name="createReviewDto">
        /// The review data to validate and create, including the associated movie identifier.
        /// </param>
        /// <returns>
        /// A <see cref="ReviewDto"/> representing the created review.
        /// </returns>
        /// <response code="201">The review was created successfully.</response>
        /// <response code="400">The request is null or contains invalid review data.</response>
        /// <response code="404">The specified movie does not exist.</response>
        /// <response code="500">An unexpected error occurred while creating the review.</response>
        [HttpPost]
        [Route("CreateAsync")]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ReviewDto>> CreateAsync(CreateReviewDto createReviewDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (createReviewDto == null)
                {
                    var ex = new ArgumentNullException(nameof(createReviewDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await createReviewDtoValidator.ValidateAsync(createReviewDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var movieExists = await movieService.ExistsAsync(createReviewDto.MovieId, cancellationToken);

                if (!movieExists)
                {
                    var ex = new ArgumentException($"Movie with Id {createReviewDto.MovieId} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {createReviewDto.MovieId} not found.");
                }

                var reviewDto = await reviewService.CreateAsync(createReviewDto, cancellationToken);

                return StatusCode(StatusCodes.Status201Created, reviewDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Deletes an existing review.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the review to delete.
        /// </param>
        /// <returns>
        /// A <see cref="StatusCodes.Status204NoContent"/> response when the review is deleted successfully.
        /// </returns>
        /// <response code="204">The review was deleted successfully.</response>
        /// <response code="400">The review identifier is less than or equal to zero.</response>
        /// <response code="404">The specified review does not exist.</response>
        /// <response code="500">An unexpected error occurred while deleting the review.</response>
        [HttpDelete]
        [Route("DeleteAsync/{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (id <= 0)
                {
                    var ex = new ArgumentException("Id must be greater than 0.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, "Id must be greater than 0.");
                }

                var exists = await reviewService.ExistsAsync(id, cancellationToken);

                if (!exists)
                {
                    var ex = new ArgumentException($"Review with Id {id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Review with Id {id} not found.");
                }

                await reviewService.DeleteAsync(id, cancellationToken);

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves all reviews.
        /// </summary>
        /// <returns>
        /// A collection of <see cref="ReviewDto"/> objects representing all reviews.
        /// </returns>
        /// <response code="200">The reviews were retrieved successfully.</response>
        /// <response code="500">An unexpected error occurred while retrieving the reviews.</response>
        [HttpGet]
        [Route("ReadAllAsync")]
        [ProducesResponseType(typeof(IEnumerable<ReviewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> ReadAllAsync()
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                var reviewDtos = await reviewService.ReadAllAsync(cancellationToken);

                return StatusCode(StatusCodes.Status200OK, reviewDtos);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a review by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the review to retrieve.</param>
        /// <returns>
        /// An HTTP 200 response containing the review when found; an HTTP 400 response
        /// when <paramref name="id"/> is less than or equal to zero; an HTTP 404 response
        /// when no review exists with the specified identifier; or an HTTP 500 response
        /// when an unexpected error occurs.
        /// </returns>
        [HttpGet]
        [Route("ReadByIdAsync")]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ReviewDto>> ReadByIdAsync(int id)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (id <= 0)
                {
                    var ex = new ArgumentException("Id must be greater than 0.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, "Id must be greater than 0.");
                }

                var reviewDto = await reviewService.ReadByIdAsync(id, cancellationToken);

                if (reviewDto.IsNullObject)
                {
                    var ex = new ArgumentException($"Review with Id {id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Review with Id {id} not found.");
                }

                return StatusCode(StatusCodes.Status200OK, reviewDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of reviews associated with the specified movie.
        /// </summary>
        /// <param name="movieId">The unique identifier of the movie.</param>
        /// <param name="paginationRequestDto">
        /// The pagination settings, including the page index and page size.
        /// </param>
        /// <returns>
        /// An <see cref="PaginationResponseDto{ReviewDto}" /> containing the reviews
        /// for the specified movie.
        /// </returns>
        [HttpGet]
        [Route("ReadByMovieIdAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<ReviewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<ReviewDto>>> ReadByMovieIdAsync(int movieId, [FromQuery] PaginationRequestDto paginationRequestDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (movieId <= 0)
                {
                    var ex = new ArgumentException("MovieId must be greater than 0.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, "MovieId must be greater than 0.");
                }

                if (paginationRequestDto == null)
                {
                    var ex = new ArgumentNullException(nameof(paginationRequestDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await paginationRequestDtoValidator.ValidateAsync(paginationRequestDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var exists = await movieService.ExistsAsync(movieId, cancellationToken);

                if (!exists)
                {
                    var ex = new ArgumentException($"Movie with Id {movieId} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {movieId} not found.");
                }

                var paginatedResultDto = await reviewService.ReadByMovieIdAsync(movieId, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of reviews submitted by the specified reviewer.
        /// </summary>
        /// <param name="reviewerName">
        /// The name of the reviewer whose reviews should be retrieved.
        /// </param>
        /// <param name="paginationRequestDto">
        /// The pagination settings, including the page index and page size.
        /// </param>
        /// <returns>
        /// A <see cref="PaginationResponseDto{ReviewDto}"/> containing the matching reviews and pagination metadata.
        /// </returns>
        /// <response code="200">The reviews were retrieved successfully.</response>
        /// <response code="400">
        /// The reviewer name is missing, the pagination request is null, or the pagination settings are invalid.
        /// </response>
        /// <response code="500">An unexpected error occurred while retrieving the reviews.</response>
        [HttpGet]
        [Route("ReadByReviewerNameAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<ReviewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<ReviewDto>>> ReadByReviewerNameAsync(string reviewerName, [FromQuery] PaginationRequestDto paginationRequestDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (string.IsNullOrEmpty(reviewerName))
                {
                    var ex = new ArgumentException("ReviewerName is required.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, "ReviewerName is required.");
                }

                if (paginationRequestDto == null)
                {
                    var ex = new ArgumentNullException(nameof(paginationRequestDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await paginationRequestDtoValidator.ValidateAsync(paginationRequestDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var paginatedResultDto = await reviewService.ReadByReviewerNameAsync(reviewerName, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Updates an existing review after validating the supplied review data.
        /// </summary>
        /// <param name="updateReviewDto">
        /// The review data containing the identifier and updated values.
        /// </param>
        /// <returns>
        /// A <see cref="StatusCodes.Status204NoContent"/> response when the review is updated successfully;
        /// a <see cref="StatusCodes.Status400BadRequest"/> response when the request is null or invalid;
        /// a <see cref="StatusCodes.Status404NotFound"/> response when the review does not exist;
        /// or a <see cref="StatusCodes.Status500InternalServerError"/> response when an unexpected error occurs.
        /// </returns>
        [HttpPut]
        [Route("UpdateAsync")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAsync(UpdateReviewDto updateReviewDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (updateReviewDto == null)
                {
                    var ex = new ArgumentNullException(nameof(updateReviewDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await updateReviewDtoValidator.ValidateAsync(updateReviewDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var exists = await reviewService.ExistsAsync(updateReviewDto.Id, cancellationToken);

                if (!exists)
                {
                    var ex = new ArgumentException($"Review with Id {updateReviewDto.Id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Review with Id {updateReviewDto.Id} not found.");
                }

                await reviewService.UpdateAsync(updateReviewDto, cancellationToken);

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
