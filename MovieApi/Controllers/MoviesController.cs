using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Movies;
using Movie.Application.Services.Interfaces;

namespace Movie.Api.Controllers
{
    /// <summary>
    /// Provides versioned HTTP endpoints for creating, retrieving, updating, and deleting
    /// movies and their associated details and genres.
    /// </summary>
    /// <param name="movieService">
    /// Service used to perform movie and movie-detail operations.
    /// </param>
    /// <param name="genreService">
    /// Service used to validate and retrieve movie genres.
    /// </param>
    /// <param name="createMovieWithMovieDetailsDtoValidator">
    /// Validator for movie creation requests containing movie details.
    /// </param>
    /// <param name="createMovieWithMovieDetailsAndGenresDtoValidator">
    /// Validator for movie creation requests containing movie details and genres.
    /// </param>
    /// <param name="updateMovieGenresDtoValidator">
    /// Validator for requests that update a movie's associated genres.
    /// </param>
    /// <param name="updateMovieWithMovieDetailsDtoValidator">
    /// Validator for requests that update a movie and its associated details.
    /// </param>
    /// <param name="updateMovieYearDtoValidator">
    /// Validator for requests that update a movie's release year.
    /// </param>
    /// <param name="updateMovieDurationDtoValidator">
    /// Validator for requests that update a movie's duration.
    /// </param>
    /// <param name="paginationRequestDtoValidator">
    /// Validator for pagination query parameters used by paginated endpoints.
    /// </param>
    [Route("api/v{version:apiVersion}/[controller]")]
    [Asp.Versioning.ApiVersion("1.0")]
    [Asp.Versioning.ApiVersion("2.0")]
    [ApiController]
    public class MoviesController(
        IMovieService movieService,
        IGenreService genreService,
        IValidator<CreateMovieWithMovieDetailsDto> createMovieWithMovieDetailsDtoValidator,
        IValidator<CreateMovieWithMovieDetailsAndGenresDto> createMovieWithMovieDetailsAndGenresDtoValidator,
        IValidator<UpdateMovieGenresDto> updateMovieGenresDtoValidator,
        IValidator<UpdateMovieWithMovieDetailsDto> updateMovieWithMovieDetailsDtoValidator,
        IValidator<UpdateMovieYearDto> updateMovieYearDtoValidator,
        IValidator<UpdateMovieDurationDto> updateMovieDurationDtoValidator,
        IValidator<PaginationRequestDto> paginationRequestDtoValidator,
        ILogger<MoviesController> logger) : ControllerBase
    {
        /// <summary>
        /// Creates a new movie with its associated movie details and genres.
        /// </summary>
        /// <param name="createMovieWithMovieDetailsAndGenresDto">
        /// The movie data, details, and genres used to create the movie.
        /// </param>
        /// <returns>
        /// Returns the created movie when successful; otherwise, returns a validation or server error response.
        /// </returns>
        [HttpPost]
        [Route("CreateWithMovieDetailsAndGenresAsync")]
        [ProducesResponseType(typeof(MovieDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MovieDto>> CreateWithMovieDetailsAndGenresAsync(CreateMovieWithMovieDetailsAndGenresDto createMovieWithMovieDetailsAndGenresDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (createMovieWithMovieDetailsAndGenresDto == null)
                {
                    var ex = new ArgumentNullException(nameof(createMovieWithMovieDetailsAndGenresDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await createMovieWithMovieDetailsAndGenresDtoValidator.ValidateAsync(createMovieWithMovieDetailsAndGenresDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var movieDto = await movieService.CreateWithMovieDetailsAndGenresAsync(createMovieWithMovieDetailsAndGenresDto, cancellationToken);

                return StatusCode(StatusCodes.Status201Created, movieDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Creates a movie together with its associated movie details.
        /// </summary>
        /// <param name="createMovieWithMovieDetailsDto">
        /// The movie and movie details to create.
        /// </param>
        /// <returns>
        /// A <see cref="MovieDto"/> representing the newly created movie.
        /// Returns <c>400 Bad Request</c> when the request is null or fails validation,
        /// <c>201 Created</c> when the movie is created successfully, or
        /// <c>500 Internal Server Error</c> when an unexpected error occurs.
        /// </returns>
        [HttpPost]
        [Route("CreateWithMovieDetailsAsync")]
        [ProducesResponseType(typeof(MovieDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MovieDto>> CreateWithMovieDetailsAsync(CreateMovieWithMovieDetailsDto createMovieWithMovieDetailsDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (createMovieWithMovieDetailsDto == null)
                {
                    var ex = new ArgumentNullException(nameof(createMovieWithMovieDetailsDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await createMovieWithMovieDetailsDtoValidator.ValidateAsync(createMovieWithMovieDetailsDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var movieDto = await movieService.CreateWithMovieDetailsAsync(createMovieWithMovieDetailsDto, cancellationToken);

                return StatusCode(StatusCodes.Status201Created, movieDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Deletes the movie with the specified identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the movie to delete.</param>
        /// <returns>
        /// A <see cref="StatusCodes.Status204NoContent"/> response when the movie is deleted;
        /// a <see cref="StatusCodes.Status400BadRequest"/> response when <paramref name="id"/> is invalid;
        /// a <see cref="StatusCodes.Status404NotFound"/> response when the movie does not exist;
        /// or a <see cref="StatusCodes.Status500InternalServerError"/> response when an unexpected error occurs.
        /// </returns>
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

                var exists = await movieService.ExistsAsync(id, cancellationToken);

                if (!exists)
                {
                    var ex = new ArgumentException($"Movie with Id {id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {id} not found.");
                }

                await movieService.DeleteAsync(id, cancellationToken);

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves all movies.
        /// </summary>
        /// <returns>
        /// An <see cref="IEnumerable{MovieDto}"/> containing all movies when successful;
        /// or a <c>500 Internal Server Error</c> response when an unexpected error occurs.
        /// </returns>
        [HttpGet]
        [Route("ReadAllAsync")]
        [ProducesResponseType(typeof(IEnumerable<MovieDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<MovieDto>>> ReadAllAsync()
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                var movieDtos = await movieService.ReadAllAsync(cancellationToken);

                return StatusCode(StatusCodes.Status200OK, movieDtos);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of movies with detailed information.
        /// </summary>
        /// <param name="paginationRequestDto">
        /// The pagination settings, including the page index and page size.
        /// </param>
        /// <returns>
        /// An HTTP 200 response containing the paginated movie details,
        /// an HTTP 400 response when the pagination request is missing or invalid,
        /// or an HTTP 500 response when an unexpected error occurs.
        /// </returns>
        [HttpGet]
        [Route("ReadAllDetailAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<MovieDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<MovieDetailDto>>> ReadAllDetailAsync([FromQuery] PaginationRequestDto paginationRequestDto)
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

                var paginatedResultDto = await movieService.ReadAllDetailAsync(paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a paginated collection of detailed movie information filtered by actor and genre name.
        /// </summary>
        /// <param name="actorName">The name of the actor used to filter the movies.</param>
        /// <param name="genreName">The name of the genre used to filter the movies.</param>
        /// <param name="paginationRequestDto">The pagination settings, including page index and page size.</param>
        /// <returns>
        /// An <see cref="ActionResult{T}"/> containing a
        /// <see cref="PaginationResponseDto{T}"/> of <see cref="MovieDetailDto"/> instances.
        /// Returns a bad request if a filter or pagination value is invalid, or an internal server error if an unexpected exception occurs.
        /// </returns>
        [HttpGet]
        [Route("ReadByActorNameAndGenreNameDetailAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<MovieDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<MovieDetailDto>>> ReadByActorNameAndGenreNameDetailAsync(string actorName, string genreName, [FromQuery] PaginationRequestDto paginationRequestDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (string.IsNullOrEmpty(actorName))
                {
                    var ex = new ArgumentException("ActorName is required.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, "ActorName is required.");
                }

                if (string.IsNullOrEmpty(genreName))
                {
                    var ex = new ArgumentException("GenreName is required.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, "GenreName is required.");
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

                var paginatedResultDto = await movieService.ReadByActorNameAndGenreNameDetailAsync(actorName, genreName, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a paginated collection of detailed movie information for movies
        /// associated with the specified actor.
        /// </summary>
        /// <param name="actorName">
        /// The name of the actor whose movies should be retrieved.
        /// </param>
        /// <param name="paginationRequestDto">
        /// The pagination settings, including the page index and page size.
        /// </param>
        /// <returns>
        /// An HTTP 200 response containing the paginated movie details when the request
        /// is successful; an HTTP 400 response when the actor name or pagination request
        /// is invalid; or an HTTP 500 response when an unexpected error occurs.
        /// </returns>
        [HttpGet]
        [Route("ReadByActorNameDetailAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<MovieDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<MovieDetailDto>>> ReadByActorNameDetailAsync(string actorName, [FromQuery] PaginationRequestDto paginationRequestDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (string.IsNullOrEmpty(actorName))
                {
                    var ex = new ArgumentException("ActorName is required.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, "ActorName is required.");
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

                var paginatedResultDto = await movieService.ReadByActorNameDetailAsync(actorName, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a paginated collection of movies associated with the specified genre.
        /// </summary>
        /// <param name="genreName">
        /// The name of the genre used to filter the movies.
        /// </param>
        /// <param name="paginationRequestDto">
        /// The pagination settings, including the page index and page size.
        /// </param>
        /// <returns>
        /// An <see cref="ActionResult{T}"/> containing a
        /// <see cref="PaginationResponseDto{T}"/> of <see cref="MovieDetailDto"/> objects
        /// when the request succeeds; otherwise, a bad-request or internal-server-error
        /// response.
        /// </returns>
        [HttpGet]
        [Route("ReadByGenreNameDetailAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<MovieDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<MovieDetailDto>>> ReadByGenreNameDetailAsync(string genreName, [FromQuery] PaginationRequestDto paginationRequestDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (string.IsNullOrEmpty(genreName))
                {
                    var ex = new ArgumentException("GenreName is required.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, "GenreName is required.");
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

                var paginatedResultDto = await movieService.ReadByGenreNameDetailAsync(genreName, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a movie by its identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the movie to retrieve.</param>
        /// <returns>
        /// A <see cref="MovieDto"/> when the movie is found;
        /// <c>400 Bad Request</c> when <paramref name="id"/> is not greater than zero;
        /// <c>404 Not Found</c> when no movie matches the specified identifier; or
        /// <c>500 Internal Server Error</c> when an unexpected error occurs.
        /// </returns>
        [HttpGet]
        [Route("ReadByIdAsync")]
        [ProducesResponseType(typeof(MovieDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MovieDto>> ReadByIdAsync(int id)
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

                var movieDto = await movieService.ReadByIdAsync(id, cancellationToken);

                if (movieDto.IsNullObject)
                {
                    var ex = new ArgumentException($"Movie with Id {id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {id} not found.");
                }

                return StatusCode(StatusCodes.Status200OK, movieDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves detailed information for a movie by its identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the movie to retrieve.</param>
        /// <returns>
        /// An <see cref="ActionResult{T}"/> containing the movie details when found;
        /// otherwise, a 400 response when the identifier is invalid, a 404 response
        /// when the movie does not exist, or a 500 response when an unexpected error occurs.
        /// </returns>
        [HttpGet]
        [Route("ReadByIdDetailAsync")]
        [ProducesResponseType(typeof(MovieDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MovieDetailDto>> ReadByIdDetailAsync(int id)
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

                var movieDetailDto = await movieService.ReadByIdDetailAsync(id, cancellationToken);

                if (movieDetailDto.IsNullObject)
                {
                    var ex = new ArgumentException($"Movie with Id {id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {id} not found.");
                }

                return StatusCode(StatusCodes.Status200OK, movieDetailDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a paginated collection of movie details for movies reviewed by the
        /// specified reviewer.
        /// </summary>
        /// <param name="reviewerName">
        /// The name of the reviewer whose reviewed movies should be retrieved.
        /// </param>
        /// <param name="paginationRequestDto">
        /// The pagination settings supplied in the query string.
        /// </param>
        /// <returns>
        /// An <see cref="ActionResult{T}"/> containing a
        /// <see cref="PaginationResponseDto{MovieDetailDto}"/> with the matching movie
        /// details and pagination metadata; otherwise, a 400 response when the reviewer
        /// name or pagination request is invalid, or a 500 response when an unexpected
        /// error occurs.
        /// </returns>
        [HttpGet]
        [Route("ReadByReviewerNameDetailAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<MovieDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<MovieDetailDto>>> ReadByReviewerNameDetailAsync(string reviewerName, [FromQuery] PaginationRequestDto paginationRequestDto)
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

                var paginatedResultDto = await movieService.ReadByReviewerNameDetailAsync(reviewerName, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of movies released between the specified years,
        /// including movies released in both boundary years.
        /// </summary>
        /// <param name="fromYear">
        /// The beginning year of the inclusive release-year range.
        /// </param>
        /// <param name="toYear">
        /// The ending year of the inclusive release-year range.
        /// </param>
        /// <param name="paginationRequestDto">
        /// The pagination settings, including the page index and page size.
        /// </param>
        /// <returns>
        /// A paginated collection of detailed movie information matching the specified
        /// inclusive year range.
        /// </returns>
        [Asp.Versioning.MapToApiVersion("2.0")]
        [HttpGet]
        [Route("ReadByYearInclusiveBetweenAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<MovieDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<MovieDetailDto>>> ReadByYearInclusiveBetweenAsync(int fromYear, int toYear, [FromQuery] PaginationRequestDto paginationRequestDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (fromYear <= 0)
                {
                    var ex = new ArgumentException("FromYear must be greater than 0.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, "FromYear must be greater than 0.");
                }

                if (toYear <= 0)
                {
                    var ex = new ArgumentException("ToYear must be greater than 0.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, "ToYear must be greater than 0.");
                }

                if (fromYear > toYear)
                {
                    var ex = new ArgumentException("FromYear must be less than or equal to ToYear.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, "FromYear must be less than or equal to ToYear.");
                }

                var paginationResponseDto = await movieService.ReadByYearInclusiveBetweenAsync(fromYear, toYear, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginationResponseDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Updates the duration of an existing movie.
        /// </summary>
        /// <param name="updateMovieDurationDto">
        /// The movie identifier and the new duration in minutes.
        /// </param>
        /// <returns>
        /// A <see cref="StatusCodes.Status204NoContent"/> response when the duration is updated;
        /// <see cref="StatusCodes.Status400BadRequest"/> when the request is null or invalid;
        /// <see cref="StatusCodes.Status404NotFound"/> when the movie does not exist; or
        /// <see cref="StatusCodes.Status500InternalServerError"/> when an unexpected error occurs.
        /// </returns>
        [HttpPatch]
        [Route("UpdateDurationAsync")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateDurationAsync(UpdateMovieDurationDto updateMovieDurationDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (updateMovieDurationDto == null)
                {
                    var ex = new ArgumentNullException(nameof(updateMovieDurationDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await updateMovieDurationDtoValidator.ValidateAsync(updateMovieDurationDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var movieExists = await movieService.ExistsAsync(updateMovieDurationDto.Id, cancellationToken);

                if (!movieExists)
                {
                    var ex = new ArgumentException($"Movie with Id {updateMovieDurationDto.Id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {updateMovieDurationDto.Id} not found.");
                }

                await movieService.UpdateDurationAsync(updateMovieDurationDto, cancellationToken);

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Updates the genres associated with an existing movie.
        /// </summary>
        /// <param name="updateMovieGenresDto">
        /// The update request containing the movie identifier and the genre identifiers to associate with the movie.
        /// </param>
        /// <returns>
        /// An HTTP 204 response when the genres are updated successfully; otherwise, an HTTP 400 response for invalid input,
        /// an HTTP 404 response when the movie or a genre cannot be found, or an HTTP 500 response when an unexpected error occurs.
        /// </returns>
        [HttpPut]
        [Route("UpdateGenresAsync")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateGenresAsync(UpdateMovieGenresDto updateMovieGenresDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (updateMovieGenresDto == null)
                {
                    var ex = new ArgumentNullException(nameof(updateMovieGenresDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await updateMovieGenresDtoValidator.ValidateAsync(updateMovieGenresDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var movieExists = await movieService.ExistsAsync(updateMovieGenresDto.Id, cancellationToken);

                if (!movieExists)
                {
                    var ex = new ArgumentException($"Movie with Id {updateMovieGenresDto.Id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {updateMovieGenresDto.Id} not found.");
                }

                foreach (var genreId in updateMovieGenresDto.GenreIds)
                {
                    var genreExists = await genreService.ExistsAsync(genreId, cancellationToken);

                    if (!genreExists)
                    {
                        var ex = new ArgumentException($"Genre with Id {genreId} not found.");
                        logger.LogError(ex, ex.Message);
                        return StatusCode(StatusCodes.Status404NotFound, $"Genre with Id {genreId} not found.");
                    }
                }

                await movieService.UpdateGenresAsync(updateMovieGenresDto, cancellationToken);

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Updates an existing movie and its associated movie details.
        /// </summary>
        /// <param name="updateMovieWithMovieDetailsDto">
        /// The update request containing the movie identifier, movie information, and associated movie details.
        /// </param>
        /// <returns>
        /// An HTTP 204 response when the movie is updated successfully; otherwise, an HTTP 400 response for invalid input,
        /// an HTTP 404 response when the movie cannot be found, or an HTTP 500 response when an unexpected error occurs.
        /// </returns>
        [HttpPut]
        [Route("UpdateWithMovieDetailsAsync")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateWithMovieDetailsAsync(UpdateMovieWithMovieDetailsDto updateMovieWithMovieDetailsDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (updateMovieWithMovieDetailsDto == null)
                {
                    var ex = new ArgumentNullException(nameof(updateMovieWithMovieDetailsDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await updateMovieWithMovieDetailsDtoValidator.ValidateAsync(updateMovieWithMovieDetailsDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var movieExists = await movieService.ExistsAsync(updateMovieWithMovieDetailsDto.Id, cancellationToken);

                if (!movieExists)
                {
                    var ex = new ArgumentException($"Movie with Id {updateMovieWithMovieDetailsDto.Id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {updateMovieWithMovieDetailsDto.Id} not found.");
                }

                await movieService.UpdateWithMovieDetailsAsync(updateMovieWithMovieDetailsDto, cancellationToken);

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Updates the release year of an existing movie.
        /// </summary>
        /// <param name="updateMovieYearDto">
        /// The movie identifier and the new release year.
        /// </param>
        /// <returns>
        /// A <see cref="StatusCodes.Status204NoContent"/> response when the movie year is updated;
        /// <see cref="StatusCodes.Status400BadRequest"/> when the request is null or invalid;
        /// <see cref="StatusCodes.Status404NotFound"/> when the specified movie does not exist; or
        /// <see cref="StatusCodes.Status500InternalServerError"/> when an unexpected error occurs.
        /// </returns>
        [HttpPatch]
        [Route("UpdateYearAsync")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateYearAsync(UpdateMovieYearDto updateMovieYearDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (updateMovieYearDto == null)
                {
                    var ex = new ArgumentNullException(nameof(updateMovieYearDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await updateMovieYearDtoValidator.ValidateAsync(updateMovieYearDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var movieExists = await movieService.ExistsAsync(updateMovieYearDto.Id, cancellationToken);

                if (!movieExists)
                {
                    var ex = new ArgumentException($"Movie with Id {updateMovieYearDto.Id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {updateMovieYearDto.Id} not found.");
                }

                await movieService.UpdateYearAsync(updateMovieYearDto, cancellationToken);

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
