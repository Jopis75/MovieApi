using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Movies;
using Movie.Application.Services.Interfaces;

[Route("api/[controller]")]
[ApiController]
public class MoviesController(
    IMovieService movieService,
    IGenreService genreService,
    IValidator<CreateMovieWithMovieDetailsDto> createMovieWithMovieDetailsDtoValidator,
    IValidator<CreateMovieWithMovieDetailsAndGenresDto> createMovieWithMovieDetailsAndGenresDtoValidator,
    IValidator<UpdateMovieGenresDto> updateMovieGenresDtoValidator,
    IValidator<UpdateMovieWithMovieDetailsDto> updateMovieWithMovieDetailsDtoValidator) : ControllerBase
{
    [HttpPost]
    [Route("CreateWithMovieDetailsAndGenresAsync")]
    [ProducesResponseType(typeof(MovieDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<MovieDto>> CreateWithMovieDetailsAndGenresAsync(CreateMovieWithMovieDetailsAndGenresDto createMovieWithMovieDetailsAndGenresDto)
    {
        try
        {
            var cancellationToken = new CancellationTokenSource().Token;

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
        try
        {
            var cancellationToken = new CancellationTokenSource().Token;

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
        try
        {
            var cancellationToken = new CancellationTokenSource().Token;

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
        try
        {
            var cancellationToken = new CancellationTokenSource().Token;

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
    [ProducesResponseType(typeof(IEnumerable<MovieDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<MovieDetailDto>>> ReadAllDetailAsync()
    {
        try
        {
            var cancellationToken = new CancellationTokenSource().Token;

            var movieDetailDtos = await movieService.ReadAllDetailAsync(cancellationToken);

            return StatusCode(StatusCodes.Status200OK, movieDetailDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpGet]
    [Route("ReadByActorNameAndGenreNameAsync")]
    [ProducesResponseType(typeof(IEnumerable<MovieDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<MovieDto>>> ReadByActorNameAndGenreNameAsync(string actorName, string genreName)
    {
        try
        {
            var cancellationToken = new CancellationTokenSource().Token;

            if (string.IsNullOrEmpty(actorName))
            {
                return StatusCode(StatusCodes.Status400BadRequest, "ActorName is required.");
            }

            if (string.IsNullOrEmpty(genreName))
            {
                return StatusCode(StatusCodes.Status400BadRequest, "GenreName is required.");
            }

            var movieDtos = await movieService.ReadByActorNameAndGenreNameAsync(actorName, genreName, cancellationToken);

            return StatusCode(StatusCodes.Status200OK, movieDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpGet]
    [Route("ReadByActorNameAsync")]
    [ProducesResponseType(typeof(IEnumerable<MovieDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<MovieDto>>> ReadByActorNameAsync(string actorName)
    {
        try
        {
            var cancellationToken = new CancellationTokenSource().Token;

            if (string.IsNullOrEmpty(actorName))
            {
                return StatusCode(StatusCodes.Status400BadRequest, "ActorName is required.");
            }

            var movieDtos = await movieService.ReadByActorNameAsync(actorName, cancellationToken);

            return StatusCode(StatusCodes.Status200OK, movieDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpGet]
    [Route("ReadByGenreNameAsync")]
    [ProducesResponseType(typeof(IEnumerable<MovieDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<MovieDto>>> ReadByGenreNameAsync(string genreName)
    {
        try
        {
            var cancellationToken = new CancellationTokenSource().Token;

            if (string.IsNullOrEmpty(genreName))
            {
                return StatusCode(StatusCodes.Status400BadRequest, "GenreName is required.");
            }

            var movieDtos = await movieService.ReadByGenreNameAsync(genreName, cancellationToken);

            return StatusCode(StatusCodes.Status200OK, movieDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpGet]
    [Route("ReadByIdAsync")]
    [ProducesResponseType(typeof(MovieDto), StatusCodes.Status200OK)]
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
    [Route("ReadByReviewerNameAsync")]
    [ProducesResponseType(typeof(IEnumerable<MovieDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<MovieDto>>> ReadByReviewerNameAsync(string reviewerName)
    {
        try
        {
            var cancellationToken = new CancellationTokenSource().Token;

            if (string.IsNullOrEmpty(reviewerName))
            {
                return StatusCode(StatusCodes.Status400BadRequest, "ReviewerName is required.");
            }

            var movieDtos = await movieService.ReadByReviewerNameAsync(reviewerName, cancellationToken);

            return StatusCode(StatusCodes.Status200OK, movieDtos);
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
        try
        {
            var cancellationToken = new CancellationTokenSource().Token;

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
        try
        {
            var cancellationToken = new CancellationTokenSource().Token;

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
}
