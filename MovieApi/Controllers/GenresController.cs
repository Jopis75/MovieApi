using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Genres;
using Movie.Application.Services.Interfaces;

namespace Movie.Api.Controllers
{
    /// <summary>
    /// Provides HTTP endpoints for creating, retrieving, updating, and deleting genres.
    /// Supports retrieving genres with pagination and managing associations between genres
    /// and movies.
    /// </summary>
    /// <param name="genreService">
    /// The service used to perform genre-related operations.
    /// </param>
    /// <param name="movieService">
    /// The service used to verify movie existence.
    /// </param>
    /// <param name="createGenreDtoValidator">
    /// The validator used to validate genre creation requests.
    /// </param>
    /// <param name="createGenreWithMovieDtoValidator">
    /// The validator used to validate genre creation requests associated with a movie.
    /// </param>
    /// <param name="updateGenreDtoValidator">
    /// The validator used to validate genre update requests.
    /// </param>
    /// <param name="paginationRequestDtoValidator">
    /// The validator used to validate pagination parameters.
    /// </param>
    [Route("api/v{version:apiVersion}/[controller]")]
    [Asp.Versioning.ApiVersion("1.0")]
    [Asp.Versioning.ApiVersion("2.0")]
    [ApiController]
    public class GenresController(
        IGenreService genreService,
        IMovieService movieService,
        IValidator<CreateGenreDto> createGenreDtoValidator,
        IValidator<CreateGenreWithMovieDto> createGenreWithMovieDtoValidator,
        IValidator<UpdateGenreDto> updateGenreDtoValidator,
        IValidator<PaginationRequestDto> paginationRequestDtoValidator,
        ILogger<GenresController> logger) : ControllerBase
    {
        /// <summary>
        /// Creates a new genre after validating the supplied genre data.
        /// </summary>
        /// <param name="createGenreDto">
        /// The data used to create the genre.
        /// </param>
        /// <returns>
        /// An <see cref="GenreDto"/> representing the newly created genre.
        /// </returns>
        /// <response code="201">The genre was created successfully.</response>
        /// <response code="400">The request data is null or fails validation.</response>
        /// <response code="500">An unexpected error occurred while creating the genre.</response>
        [HttpPost]
        [Route("CreateAsync")]
        [ProducesResponseType(typeof(GenreDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<GenreDto>> CreateAsync(CreateGenreDto createGenreDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (createGenreDto == null)
                {
                    var ex = new ArgumentNullException(nameof(createGenreDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await createGenreDtoValidator.ValidateAsync(createGenreDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var genreDto = await genreService.CreateAsync(createGenreDto, cancellationToken);

                return StatusCode(StatusCodes.Status201Created, genreDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Creates a new genre and associates it with an existing movie.
        /// </summary>
        /// <param name="createGenreWithMovieDto">
        /// The genre and movie association data used to create the genre.
        /// </param>
        /// <returns>
        /// An HTTP 201 response containing the created genre, or an appropriate error response
        /// when the request is invalid, the movie does not exist, or an unexpected error occurs.
        /// </returns>
        [HttpPost]
        [Route("CreateWithMovieAsync")]
        [ProducesResponseType(typeof(GenreDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<GenreDto>> CreateWithMovieAsync(CreateGenreWithMovieDto createGenreWithMovieDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (createGenreWithMovieDto == null)
                {
                    var ex = new ArgumentNullException(nameof(createGenreWithMovieDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await createGenreWithMovieDtoValidator.ValidateAsync(createGenreWithMovieDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var movieExists = await movieService.ExistsAsync(createGenreWithMovieDto.MovieId, cancellationToken);

                if (!movieExists)
                {
                    var ex = new ArgumentException($"Movie with Id {createGenreWithMovieDto.MovieId} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {createGenreWithMovieDto.MovieId} not found.");
                }

                var genreDto = await genreService.CreateWithMovieAsync(createGenreWithMovieDto, cancellationToken);

                return StatusCode(StatusCodes.Status201Created, genreDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Deletes the genre identified by the specified ID.
        /// </summary>
        /// <param name="id">The unique identifier of the genre to delete.</param>
        /// <returns>
        /// An HTTP 204 response when the genre is deleted successfully; otherwise, an HTTP 400 response
        /// when the ID is invalid, an HTTP 404 response when the genre does not exist, or an HTTP 500
        /// response when an unexpected error occurs.
        /// </returns>
        /// <response code="204">The genre was deleted successfully.</response>
        /// <response code="400">The genre ID is less than or equal to zero.</response>
        /// <response code="404">The specified genre was not found.</response>
        /// <response code="500">An unexpected error occurred while deleting the genre.</response>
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

                var exists = await genreService.ExistsAsync(id, cancellationToken);

                if (!exists)
                {
                    var ex = new ArgumentException($"Genre with Id {id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Genre with Id {id} not found.");
                }

                await genreService.DeleteAsync(id, cancellationToken);

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of all genres after validating the pagination request.
        /// </summary>
        /// <param name="paginationRequestDto">
        /// The pagination settings, including the page index and page size.
        /// </param>
        /// <returns>
        /// A paginated collection of <see cref="GenreDto"/> objects, or an appropriate error response
        /// when the request is invalid or an unexpected error occurs.
        /// </returns>
        /// <response code="200">The paginated list of genres was retrieved successfully.</response>
        /// <response code="400">The pagination request is null or fails validation.</response>
        /// <response code="500">An unexpected error occurred while retrieving the genres.</response>
        [HttpGet]
        [Route("ReadAllAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<GenreDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<GenreDto>>> ReadAllAsync([FromQuery] PaginationRequestDto paginationRequestDto)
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

                var paginatedResultDto = await genreService.ReadAllAsync(paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a genre by its unique identifier.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the genre to retrieve.
        /// </param>
        /// <returns>
        /// An <see cref="GenreDto"/> containing the requested genre, or an appropriate error response
        /// when the identifier is invalid, the genre does not exist, or an unexpected error occurs.
        /// </returns>
        /// <response code="200">The genre was retrieved successfully.</response>
        /// <response code="400">The genre identifier must be greater than zero.</response>
        /// <response code="404">No genre was found with the specified identifier.</response>
        /// <response code="500">An unexpected error occurred while retrieving the genre.</response>
        [HttpGet]
        [Route("ReadByIdAsync")]
        [ProducesResponseType(typeof(GenreDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<GenreDto>> ReadByIdAsync(int id)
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

                var genreDto = await genreService.ReadByIdAsync(id, cancellationToken);

                if (genreDto.IsNullObject)
                {
                    var ex = new ArgumentException($"Genre with Id {id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Genre with Id {id} not found.");
                }

                return StatusCode(StatusCodes.Status200OK, genreDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of genres associated with the specified movie.
        /// </summary>
        /// <param name="movieId">The unique identifier of the movie.</param>
        /// <param name="paginationRequestDto">
        /// The pagination parameters used to specify the page index and page size.
        /// </param>
        /// <returns>
        /// A paginated collection of genres associated with the movie.
        /// Returns <see cref="StatusCodes.Status400BadRequest"/> when the movie identifier
        /// or pagination parameters are invalid, <see cref="StatusCodes.Status404NotFound"/>
        /// when the movie does not exist, or
        /// <see cref="StatusCodes.Status500InternalServerError"/> when an unexpected error occurs.
        /// </returns>
        [HttpGet]
        [Route("ReadByMovieIdAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<GenreDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<GenreDto>>> ReadByMovieIdAsync(int movieId, [FromQuery] PaginationRequestDto paginationRequestDto)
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

                var paginatedResultDto = await genreService.ReadByMovieIdAsync(movieId, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Updates an existing genre after validating the supplied genre data.
        /// </summary>
        /// <param name="updateGenreDto">
        /// The genre data containing the identifier and updated values.
        /// </param>
        /// <returns>
        /// Returns <see cref="StatusCodes.Status204NoContent"/> when the genre is updated successfully;
        /// <see cref="StatusCodes.Status400BadRequest"/> when the request is null or validation fails;
        /// <see cref="StatusCodes.Status404NotFound"/> when the genre does not exist; or
        /// <see cref="StatusCodes.Status500InternalServerError"/> when an unexpected error occurs.
        /// </returns>
        [HttpPut]
        [Route("UpdateAsync")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAsync(UpdateGenreDto updateGenreDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (updateGenreDto == null)
                {
                    var ex = new ArgumentNullException(nameof(updateGenreDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await updateGenreDtoValidator.ValidateAsync(updateGenreDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var exists = await genreService.ExistsAsync(updateGenreDto.Id, cancellationToken);

                if (!exists)
                {
                    var ex = new ArgumentException($"Genre with Id {updateGenreDto.Id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Genre with Id {updateGenreDto.Id} not found.");
                }

                await genreService.UpdateAsync(updateGenreDto, cancellationToken);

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
