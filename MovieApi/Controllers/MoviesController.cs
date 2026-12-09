using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Movies;
using Movie.Application.Services.Interfaces;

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
    IValidator<PaginationRequestDto> paginationRequestDtoValidator) : ControllerBase
{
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
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await createMovieWithMovieDetailsAndGenresDtoValidator.ValidateAsync(createMovieWithMovieDetailsAndGenresDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var movieDto = await movieService.CreateWithMovieDetailsAndGenresAsync(createMovieWithMovieDetailsAndGenresDto, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, movieDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await createMovieWithMovieDetailsDtoValidator.ValidateAsync(createMovieWithMovieDetailsDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var movieDto = await movieService.CreateWithMovieDetailsAsync(createMovieWithMovieDetailsDto, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, movieDto);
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

            var exists = await movieService.ExistsAsync(id, cancellationToken);

            if (!exists)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {id} not found.");
            }

            await movieService.DeleteAsync(id, cancellationToken);

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await paginationRequestDtoValidator.ValidateAsync(paginationRequestDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var paginatedResultDto = await movieService.ReadAllDetailAsync(paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

            return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest, "ActorName is required.");
            }

            if (string.IsNullOrEmpty(genreName))
            {
                return StatusCode(StatusCodes.Status400BadRequest, "GenreName is required.");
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

            var paginatedResultDto = await movieService.ReadByActorNameAndGenreNameDetailAsync(actorName, genreName, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

            return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest, "ActorName is required.");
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

            var paginatedResultDto = await movieService.ReadByActorNameDetailAsync(actorName, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

            return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest, "GenreName is required.");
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

            var paginatedResultDto = await movieService.ReadByGenreNameDetailAsync(genreName, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

            return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpGet]
    [Route("ReadByIdAsync")]
    [ProducesResponseType(typeof(MovieDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<MovieDto>> ReadByIdAsync(int id)
    {
        try
        {
            var cancellationToken = new CancellationTokenSource().Token;

            if (id <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "Id must be greater than 0.");
            }

            var movieDto = await movieService.ReadByIdAsync(id, cancellationToken);

            if (movieDto.IsNullObject)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {id} not found.");
            }

            return StatusCode(StatusCodes.Status200OK, movieDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpGet]
    [Route("ReadByIdDetailAsync")]
    [ProducesResponseType(typeof(MovieDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<MovieDetailDto>> ReadByIdDetailAsync(int id)
    {
        try
        {
            var cancellationToken = new CancellationTokenSource().Token;

            if (id <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "Id must be greater than 0.");
            }

            var movieDetailDto = await movieService.ReadByIdDetailAsync(id, cancellationToken);

            if (movieDetailDto.IsNullObject)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {id} not found.");
            }

            return StatusCode(StatusCodes.Status200OK, movieDetailDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest, "ReviewerName is required.");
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

            var paginatedResultDto = await movieService.ReadByReviewerNameDetailAsync(reviewerName, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

            return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [Asp.Versioning.MapToApiVersion("2.0")]
    [HttpGet]
    [Route("ReadByYearInclusiveBetweenAsync")]
    [ProducesResponseType(typeof(PaginationResponseDto<MovieDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PaginationResponseDto<MovieDetailDto>>> ReadByYearInclusiveBetweenAsync(int fromYear, int toYear, PaginationRequestDto paginationRequestDto)
    {
        var cancellationToken = new CancellationTokenSource().Token;

        try
        {
            if (fromYear <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "FromYear must be greater than 0.");
            }

            if (toYear <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "ToYear must be greater than 0.");
            }

            if (fromYear > toYear)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "FromYear must be less than or equal to ToYear.");
            }

            var movieDto = await movieService.ReadByYearInclusiveBetweenAsync(fromYear, toYear, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

            return StatusCode(StatusCodes.Status200OK, movieDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await updateMovieDurationDtoValidator.ValidateAsync(updateMovieDurationDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var movieExists = await movieService.ExistsAsync(updateMovieDurationDto.Id, cancellationToken);

            if (!movieExists)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {updateMovieDurationDto.Id} not found.");
            }

            await movieService.UpdateDurationAsync(updateMovieDurationDto, cancellationToken);

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await updateMovieGenresDtoValidator.ValidateAsync(updateMovieGenresDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var movieExists = await movieService.ExistsAsync(updateMovieGenresDto.Id, cancellationToken);

            if (!movieExists)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {updateMovieGenresDto.Id} not found.");
            }

            foreach (var genreId in updateMovieGenresDto.GenreIds)
            {
                var genreExists = await genreService.ExistsAsync(genreId, cancellationToken);

                if (!genreExists)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Genre with Id {genreId} not found.");
                }
            }

            await movieService.UpdateGenresAsync(updateMovieGenresDto, cancellationToken);

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await updateMovieWithMovieDetailsDtoValidator.ValidateAsync(updateMovieWithMovieDetailsDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var movieExists = await movieService.ExistsAsync(updateMovieWithMovieDetailsDto.Id, cancellationToken);

            if (!movieExists)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {updateMovieWithMovieDetailsDto.Id} not found.");
            }

            await movieService.UpdateWithMovieDetailsAsync(updateMovieWithMovieDetailsDto, cancellationToken);

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await updateMovieYearDtoValidator.ValidateAsync(updateMovieYearDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var movieExists = await movieService.ExistsAsync(updateMovieYearDto.Id, cancellationToken);

            if (!movieExists)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {updateMovieYearDto.Id} not found.");
            }

            await movieService.UpdateYearAsync(updateMovieYearDto, cancellationToken);

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }
}
