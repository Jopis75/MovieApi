using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Actors;
using Movie.Application.Dtos.Common;
using Movie.Application.Services.Interfaces;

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
    IValidator<PaginationRequestDto> paginationRequestDtoValidator) : ControllerBase
{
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
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await createActorDtoValidator.ValidateAsync(createActorDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var actorDtos = await actorService.CreateAsync(createActorDto, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, actorDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await createActorWithMovieDtoValidator.ValidateAsync(createActorWithMovieDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var movieExists = await movieService.ExistsAsync(createActorWithMovieDto.MovieId, cancellationToken);

            if (!movieExists)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {createActorWithMovieDto.MovieId} not found.");
            }

            var actorDto = await actorService.CreateWithMovieAsync(createActorWithMovieDto, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, actorDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest, "Id must be greater than 0.");
            }

            var exists = await actorService.ExistsAsync(id, cancellationToken);

            if (!exists)
            {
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
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await paginationRequestDtoValidator.ValidateAsync(paginationRequestDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var paginatedResultDto = await actorService.ReadAllAsync(paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

            return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest, "Id must be greater than 0.");
            }

            var actorDto = await actorService.ReadByIdAsync(id, cancellationToken);

            if (actorDto.IsNullObject)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"Actor with Id {id} not found.");
            }

            return StatusCode(StatusCodes.Status200OK, actorDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest, "MovieId must be greater than 0.");
            }

            if (paginationRequestDto == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await paginationRequestDtoValidator.ValidateAsync(paginationRequestDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var exists = await movieService.ExistsAsync(movieId, cancellationToken);

            if (!exists)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {movieId} not found.");
            }

            var paginatedResultDto = await actorService.ReadByMovieIdAsync(movieId, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

            return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await updateActorDtoValidator.ValidateAsync(updateActorDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var exists = await actorService.ExistsAsync(updateActorDto.Id, cancellationToken);

            if (!exists)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"Actor with Id {updateActorDto.Id} not found.");
            }

            await actorService.UpdateAsync(updateActorDto, cancellationToken);

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }
}
