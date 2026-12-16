using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.MovieDetails;
using Movie.Application.Services.Interfaces;

namespace Movie.Api.Controllers
{
    /// <summary>
    /// Provides HTTP endpoints for retrieving and updating movie details.
    /// </summary>
    /// <param name="movieDetailsService">
    /// Provides access to movie details data and operations.
    /// </param>
    /// <param name="movieService">
    /// Provides access to movie data used to verify that movies exist.
    /// </param>
    /// <param name="updateMovieDetailsBudgetDtoValidator">
    /// Validates requests that update a movie's budget.
    /// </param>
    /// <param name="updateMovieDetailsDtoValidator">
    /// Validates requests that update movie details.
    /// </param>
    /// <param name="updateMovieDetailsSynopsisDtoValidator">
    /// Validates requests that update a movie's synopsis.
    /// </param>
    /// <param name="paginationRequestDtoValidator">
    /// Validates pagination parameters used by read operations.
    /// </param>
    [Route("api/v{version:apiVersion}/[controller]")]
    [Asp.Versioning.ApiVersion("1.0")]
    [Asp.Versioning.ApiVersion("2.0")]
    [ApiController]
    public class MovieDetailsController(
        IMovieDetailsService movieDetailsService,
        IMovieService movieService,
        IValidator<UpdateMovieDetailsBudgetDto> updateMovieDetailsBudgetDtoValidator,
        IValidator<UpdateMovieDetailsDto> updateMovieDetailsDtoValidator,
        IValidator<UpdateMovieDetailsSynopsisDto> updateMovieDetailsSynopsisDtoValidator,
        IValidator<PaginationRequestDto> paginationRequestDtoValidator,
        ILogger<MovieDetailsController> logger) : ControllerBase
    {
        /// <summary>
        /// Retrieves a paginated collection of movie details.
        /// </summary>
        /// <param name="paginationRequestDto">
        /// The pagination parameters, including the requested page index and page size.
        /// </param>
        /// <returns>
        /// An <see cref="ActionResult{T}"/> containing a
        /// <see cref="PaginationResponseDto{T}"/> of <see cref="MovieDetailsDto"/> objects
        /// when the request succeeds; otherwise, a bad-request or server-error response.
        /// </returns>
        [HttpGet]
        [Route("ReadAllAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<MovieDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<MovieDetailsDto>>> ReadAllAsync([FromQuery] PaginationRequestDto paginationRequestDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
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

                var paginatedResultDto = await movieDetailsService.ReadAllAsync(paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves movie details by their unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the movie details to retrieve.</param>
        /// <returns>
        /// An HTTP 200 response containing the movie details when found;
        /// an HTTP 400 response when the identifier is not greater than zero;
        /// an HTTP 404 response when no matching movie details exist; or
        /// an HTTP 500 response when an unexpected error occurs.
        /// </returns>
        [HttpGet]
        [Route("ReadByIdAsync")]
        [ProducesResponseType(typeof(MovieDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MovieDetailsDto>> ReadByIdAsync(int id)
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

                var movieDetailsDto = await movieDetailsService.ReadByIdAsync(id, cancellationToken);

                if (movieDetailsDto.IsNullObject)
                {
                    var ex = new ArgumentException($"MovieDetails with Id {id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"MovieDetails with Id {id} not found.");
                }

                return StatusCode(StatusCodes.Status200OK, movieDetailsDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of details for the specified movie.
        /// </summary>
        /// <param name="movieId">The unique identifier of the movie.</param>
        /// <param name="paginationRequestDto">
        /// The pagination settings, including the requested page index and page size.
        /// </param>
        /// <returns>
        /// An HTTP 200 response containing the paginated movie details when the request
        /// is valid and the movie exists; otherwise, an HTTP 400 response for invalid
        /// input, an HTTP 404 response when the movie is not found, or an HTTP 500
        /// response when an unexpected error occurs.
        /// </returns>
        [HttpGet]
        [Route("ReadByMovieIdAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<MovieDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<MovieDetailsDto>>> ReadByMovieIdAsync(int movieId, [FromQuery] PaginationRequestDto paginationRequestDto)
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

                var paginatedResultDto = await movieDetailsService.ReadByMovieIdAsync(movieId, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Updates an existing movie details record.
        /// </summary>
        /// <param name="updateMovieDetailsDto">
        /// The movie details data to validate and update.
        /// </param>
        /// <returns>
        /// A <see cref="StatusCodes.Status204NoContent"/> response when the movie details
        /// are updated successfully; otherwise, a bad request, not found, or internal
        /// server error response.
        /// </returns>
        [HttpPut]
        [Route("UpdateAsync")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAsync(UpdateMovieDetailsDto updateMovieDetailsDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (updateMovieDetailsDto == null)
                {
                    var ex = new ArgumentNullException(nameof(updateMovieDetailsDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await updateMovieDetailsDtoValidator.ValidateAsync(updateMovieDetailsDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var exists = await movieDetailsService.ExistsAsync(updateMovieDetailsDto.Id, cancellationToken);

                if (!exists)
                {
                    var ex = new ArgumentException($"MovieDetails with Id {updateMovieDetailsDto.Id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"MovieDetails with Id {updateMovieDetailsDto.Id} not found.");
                }

                await movieDetailsService.UpdateAsync(updateMovieDetailsDto, cancellationToken);

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Updates the budget for an existing movie's details.
        /// </summary>
        /// <param name="updateMovieDetailsBudgetDto">
        /// The movie details identifier and the new budget value.
        /// </param>
        /// <returns>
        /// Returns <see cref="StatusCodes.Status204NoContent"/> when the budget is updated successfully;
        /// <see cref="StatusCodes.Status400BadRequest"/> when the request is null or invalid;
        /// <see cref="StatusCodes.Status404NotFound"/> when the movie details record does not exist;
        /// or <see cref="StatusCodes.Status500InternalServerError"/> when an unexpected error occurs.
        /// </returns>
        [HttpPatch]
        [Route("UpdateBudgetAsync")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateBudgetAsync(UpdateMovieDetailsBudgetDto updateMovieDetailsBudgetDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (updateMovieDetailsBudgetDto == null)
                {
                    var ex = new ArgumentNullException(nameof(updateMovieDetailsBudgetDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await updateMovieDetailsBudgetDtoValidator.ValidateAsync(updateMovieDetailsBudgetDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var exists = await movieDetailsService.ExistsAsync(updateMovieDetailsBudgetDto.Id, cancellationToken);

                if (!exists)
                {
                    var ex = new ArgumentException($"MovieDetails with Id {updateMovieDetailsBudgetDto.Id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"MovieDetails with Id {updateMovieDetailsBudgetDto.Id} not found.");
                }

                await movieDetailsService.UpdateBudgetAsync(updateMovieDetailsBudgetDto, cancellationToken);

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Updates the synopsis for an existing movie.
        /// </summary>
        /// <param name="updateMovieDetailsSynopsisDto">
        /// The movie identifier and updated synopsis.
        /// </param>
        /// <returns>
        /// A 204 No Content response when the synopsis is updated; otherwise, a 400 Bad Request,
        /// 404 Not Found, or 500 Internal Server Error response.
        /// </returns>
        [HttpPatch]
        [Route("UpdateSynopsisAsync")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateSynopsisAsync(UpdateMovieDetailsSynopsisDto updateMovieDetailsSynopsisDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (updateMovieDetailsSynopsisDto == null)
                {
                    var ex = new ArgumentNullException(nameof(updateMovieDetailsSynopsisDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await updateMovieDetailsSynopsisDtoValidator.ValidateAsync(updateMovieDetailsSynopsisDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var exists = await movieDetailsService.ExistsAsync(updateMovieDetailsSynopsisDto.Id, cancellationToken);

                if (!exists)
                {
                    var ex = new ArgumentException($"MovieDetails with Id {updateMovieDetailsSynopsisDto.Id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"MovieDetails with Id {updateMovieDetailsSynopsisDto.Id} not found.");
                }

                await movieDetailsService.UpdateSynopsisAsync(updateMovieDetailsSynopsisDto, cancellationToken);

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
