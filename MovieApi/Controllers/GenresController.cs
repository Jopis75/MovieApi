using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Genres;
using Movie.Application.Services.Interfaces;

namespace MovieApi.Controllers
{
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
        IValidator<PaginationRequestDto> paginationRequestDtoValidator) : ControllerBase
    {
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
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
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
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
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
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await paginationRequestDtoValidator.ValidateAsync(paginationRequestDto);

                if (!validationResult.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var paginatedResultDto = await genreService.ReadAllAsync(paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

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

                var paginatedResultDto = await genreService.ReadByMovieIdAsync(movieId, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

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
        public async Task<IActionResult> UpdateAsync(UpdateGenreDto updateGenreDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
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
