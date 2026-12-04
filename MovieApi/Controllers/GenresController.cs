using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Genres;
using Movie.Application.Services.Interfaces;

namespace MovieApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenresController(
        IGenreService genreService,
        IMovieService movieService,
        IValidator<CreateGenreDto> createGenreDtoValidator,
        IValidator<CreateGenreWithMovieDto> createGenreWithMovieDtoValidator,
        IValidator<UpdateGenreDto> updateGenreDtoValidator) : ControllerBase
    {
        [HttpPost]
        [Route("CreateAsync")]
        [ProducesResponseType(typeof(GenreDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<GenreDto>> CreateAsync(CreateGenreDto createGenreDto)
        {
            try
            {
                var cancellationToken = new CancellationTokenSource().Token;

                if (createGenreDto == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await createGenreDtoValidator.ValidateAsync(createGenreDto);

                if (!validationResult.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var genreDto = await genreService.CreateAsync(createGenreDto, cancellationToken);

                return StatusCode(StatusCodes.Status201Created, genreDto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        [Route("CreateWithMovieAsync")]
        [ProducesResponseType(typeof(GenreDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<GenreDto>> CreateWithMovieAsync(CreateGenreWithMovieDto createGenreWithMovieDto)
        {
            try
            {
                var cancellationToken = new CancellationTokenSource().Token;

                if (createGenreWithMovieDto == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await createGenreWithMovieDtoValidator.ValidateAsync(createGenreWithMovieDto);

                if (!validationResult.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var movieExists = await movieService.ExistsAsync(createGenreWithMovieDto.MovieId, cancellationToken);

                if (!movieExists)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {createGenreWithMovieDto.MovieId} not found.");
                }

                var genreDto = await genreService.CreateWithMovieAsync(createGenreWithMovieDto, cancellationToken);

                return StatusCode(StatusCodes.Status201Created, genreDto);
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

                var exists = await genreService.ExistsAsync(id, cancellationToken);

                if (!exists)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Genre with Id {id} not found.");
                }

                await genreService.DeleteAsync(id, cancellationToken);

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("ReadAllAsync")]
        [ProducesResponseType(typeof(IEnumerable<GenreDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<GenreDto>>> ReadAllAsync()
        {
            try
            {
                var cancellationToken = new CancellationTokenSource().Token;

                var genreDtos = await genreService.ReadAllAsync(cancellationToken);

                return StatusCode(StatusCodes.Status200OK, genreDtos);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("ReadByIdAsync")]
        [ProducesResponseType(typeof(GenreDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<GenreDto>> ReadByIdAsync(int id)
        {
            try
            {
                var cancellationToken = new CancellationTokenSource().Token;

                if (id <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Id must be greater than 0.");
                }

                var genreDto = await genreService.ReadByIdAsync(id, cancellationToken);

                if (genreDto.IsNullObject)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Genre with Id {id} not found.");
                }

                return StatusCode(StatusCodes.Status200OK, genreDto);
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
        public async Task<IActionResult> UpdateAsync(UpdateGenreDto updateGenreDto)
        {
            try
            {
                var cancellationToken = new CancellationTokenSource().Token;

                if (updateGenreDto == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await updateGenreDtoValidator.ValidateAsync(updateGenreDto);

                if (!validationResult.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var exists = await genreService.ExistsAsync(updateGenreDto.Id, cancellationToken);

                if (!exists)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Genre with Id {updateGenreDto.Id} not found.");
                }

                await genreService.UpdateAsync(updateGenreDto, cancellationToken);

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
