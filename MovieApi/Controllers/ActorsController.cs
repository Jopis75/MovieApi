using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Actors;
using Movie.Application.Dtos.Common;
using Movie.Application.Services.Interfaces;

namespace Movie.Api.Controllers
{
    /// <summary>
    /// Provides HTTP API endpoints for creating, retrieving, updating, and deleting actors.
    /// </summary>
    /// <remarks>
    /// This controller supports API versions 1.0 and 2.0 and delegates actor-related
    /// operations to <see cref="IActorService"/>. Movie-related validations are delegated
    /// to <see cref="IMovieService"/>.
    /// </remarks>
    /// <param name="actorService">
    /// The service used to manage actors.
    /// </param>
    /// <param name="movieService">
    /// The service used to verify movie existence when associating actors with movies.
    /// </param>
    /// <param name="createActorDtoValidator">
    /// The validator for actor creation requests.
    /// </param>
    /// <param name="createActorWithMovieDtoValidator">
    /// The validator for actor creation requests that include a movie association.
    /// </param>
    /// <param name="updateActorDtoValidator">
    /// The validator for actor update requests.
    /// </param>
    /// <param name="paginationRequestDtoValidator">
    /// The validator for pagination request parameters.
    /// </param>
    [Route("api/v{version:apiVersion}/[controller]")]
    [Asp.Versioning.ApiVersion("1.0")]
    [Asp.Versioning.ApiVersion("2.0")]
    [ApiController]
    public class ActorsController(
        IActorService actorService,
        IMovieService movieService,
        IValidator<CreateActorDto> createActorDtoValidator,
        IValidator<CreateActorWithMovieDto> createActorWithMovieDtoValidator,
        IValidator<UpdateActorDto> updateActorDtoValidator,
        IValidator<PaginationRequestDto> paginationRequestDtoValidator,
        ILogger<ActorsController> logger) : ControllerBase
    {
        /// <summary>
        /// Creates a new actor after validating the supplied actor data.
        /// </summary>
        /// <param name="createActorDto">
        /// The data used to create the actor.
        /// </param>
        /// <returns>
        /// A <see cref="StatusCodes.Status201Created"/> response containing the created actor,
        /// a <see cref="StatusCodes.Status400BadRequest"/> response when the input is null or
        /// invalid, or a <see cref="StatusCodes.Status500InternalServerError"/> response when
        /// an unexpected error occurs.
        /// </returns>
        [HttpPost]
        [Route("CreateAsync")]
        [ProducesResponseType(typeof(ActorDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ActorDto>> CreateAsync(CreateActorDto createActorDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (createActorDto == null)
                {
                    var ex = new ArgumentNullException(nameof(createActorDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await createActorDtoValidator.ValidateAsync(createActorDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var actorDtos = await actorService.CreateAsync(createActorDto, cancellationToken);

                return StatusCode(StatusCodes.Status201Created, actorDtos);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Creates a new actor and associates the actor with an existing movie.
        /// </summary>
        /// <param name="createActorWithMovieDto">
        /// The actor and movie association data used to create the actor.
        /// </param>
        /// <returns>
        /// Returns the newly created actor with a <see cref="StatusCodes.Status201Created" />
        /// response. Returns <see cref="StatusCodes.Status400BadRequest" /> when the request
        /// is null or validation fails, <see cref="StatusCodes.Status404NotFound" /> when the
        /// specified movie does not exist, or <see cref="StatusCodes.Status500InternalServerError" />
        /// when an unexpected error occurs.
        /// </returns>
        [HttpPost]
        [Route("CreateWithMovieAsync")]
        [ProducesResponseType(typeof(ActorDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ActorDto>> CreateWithMovieAsync(CreateActorWithMovieDto createActorWithMovieDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (createActorWithMovieDto == null)
                {
                    var ex = new ArgumentNullException(nameof(createActorWithMovieDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await createActorWithMovieDtoValidator.ValidateAsync(createActorWithMovieDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var movieExists = await movieService.ExistsAsync(createActorWithMovieDto.MovieId, cancellationToken);

                if (!movieExists)
                {
                    var ex = new ArgumentException($"Movie with Id {createActorWithMovieDto.MovieId} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {createActorWithMovieDto.MovieId} not found.");
                }

                var actorDto = await actorService.CreateWithMovieAsync(createActorWithMovieDto, cancellationToken);

                return StatusCode(StatusCodes.Status201Created, actorDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Deletes an actor by identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the actor to delete.</param>
        /// <returns>
        /// An HTTP 204 response when the actor is deleted;
        /// an HTTP 400 response when the identifier is not greater than zero;
        /// an HTTP 404 response when the actor does not exist;
        /// or an HTTP 500 response when an unexpected error occurs.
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

                var exists = await actorService.ExistsAsync(id, cancellationToken);

                if (!exists)
                {
                    var ex = new ArgumentException($"Actor with Id {id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Actor with Id {id} not found.");
                }

                await actorService.DeleteAsync(id, cancellationToken);

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of actors.
        /// </summary>
        /// <param name="paginationRequestDto">
        /// The pagination settings, including the requested page index and page size.
        /// </param>
        /// <returns>
        /// An <see cref="ActionResult{T}" /> containing the paginated actor results.
        /// </returns>
        [HttpGet]
        [Route("ReadAllAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<ActorDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<ActorDto>>> ReadAllAsync([FromQuery] PaginationRequestDto paginationRequestDto)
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

                var paginatedResultDto = await actorService.ReadAllAsync(paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves an actor by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the actor to retrieve.</param>
        /// <returns>
        /// An <see cref="ActorDto"/> with an HTTP 200 response when the actor is found;
        /// an HTTP 400 response when <paramref name="id"/> is not greater than zero;
        /// an HTTP 404 response when no actor exists with the specified identifier;
        /// or an HTTP 500 response when an unexpected error occurs.
        /// </returns>
        [HttpGet]
        [Route("ReadByIdAsync")]
        [ProducesResponseType(typeof(ActorDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ActorDto>> ReadByIdAsync(int id)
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

                var actorDto = await actorService.ReadByIdAsync(id, cancellationToken);

                if (actorDto.IsNullObject)
                {
                    var ex = new ArgumentException($"Actor with Id {id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Actor with Id {id} not found.");
                }

                return StatusCode(StatusCodes.Status200OK, actorDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a paginated list of actors associated with the specified movie.
        /// </summary>
        /// <param name="movieId">The unique identifier of the movie.</param>
        /// <param name="paginationRequestDto">
        /// The pagination settings, including the page index and page size.
        /// </param>
        /// <returns>
        /// An <see cref="ActionResult{TValue}"/> containing a
        /// <see cref="PaginationResponseDto{ActorDto}"/> with the matching actors.
        /// Returns <c>400 Bad Request</c> when the movie identifier or pagination
        /// settings are invalid, <c>404 Not Found</c> when the movie does not exist,
        /// or <c>500 Internal Server Error</c> when an unexpected error occurs.
        /// </returns>
        [HttpGet]
        [Route("ReadByMovieIdAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<ActorDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<ActorDto>>> ReadByMovieIdAsync(int movieId, [FromQuery] PaginationRequestDto paginationRequestDto)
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

                var paginatedResultDto = await actorService.ReadByMovieIdAsync(movieId, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Updates an existing actor.
        /// </summary>
        /// <param name="updateActorDto">
        /// The actor data to update, including the actor's identifier and modified properties.
        /// </param>
        /// <returns>
        /// A <see cref="StatusCodes.Status204NoContent"/> response when the actor is updated successfully;
        /// <see cref="StatusCodes.Status400BadRequest"/> when the request is null or fails validation;
        /// <see cref="StatusCodes.Status404NotFound"/> when the actor does not exist; or
        /// <see cref="StatusCodes.Status500InternalServerError"/> when an unexpected error occurs.
        /// </returns>
        [HttpPut]
        [Route("UpdateAsync")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAsync(UpdateActorDto updateActorDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (updateActorDto == null)
                {
                    var ex = new ArgumentNullException(nameof(updateActorDto));
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await updateActorDtoValidator.ValidateAsync(updateActorDto);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var exists = await actorService.ExistsAsync(updateActorDto.Id, cancellationToken);

                if (!exists)
                {
                    var ex = new ArgumentException($"Actor with Id {updateActorDto.Id} not found.");
                    logger.LogError(ex, ex.Message);
                    return StatusCode(StatusCodes.Status404NotFound, $"Actor with Id {updateActorDto.Id} not found.");
                }

                await actorService.UpdateAsync(updateActorDto, cancellationToken);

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
