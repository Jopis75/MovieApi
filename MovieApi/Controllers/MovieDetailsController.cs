using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.MovieDetails;
using Movie.Application.Services.Interfaces;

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
    IValidator<PaginationRequestDto> paginationRequestDtoValidator) : ControllerBase
{
    //[HttpDelete]
    //[Route("DeleteAsync/{id}")]
    //[ProducesResponseType(StatusCodes.Status204NoContent)]
    //[ProducesResponseType(StatusCodes.Status400BadRequest)]
    //[ProducesResponseType(StatusCodes.Status404NotFound)]
    //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
    //public async Task<IActionResult> DeleteAsync(int id)
    //{
    //    var cancellationToken = new CancellationTokenSource().Token;

    //    try
    //    {
    //        if (id <= 0)
    //        {
    //            return StatusCode(StatusCodes.Status400BadRequest, "Id must be greater than 0.");
    //        }

    //        var exists = await movieDetailsService.ExistsAsync(id, cancellationToken);

    //        if (!exists)
    //        {
    //            return StatusCode(StatusCodes.Status404NotFound, $"MovieDetails with Id {id} not found.");
    //        }

    //        await movieDetailsService.DeleteAsync(id, cancellationToken);

    //        return StatusCode(StatusCodes.Status204NoContent);
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
    //    }
    //}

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
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await paginationRequestDtoValidator.ValidateAsync(paginationRequestDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var paginatedResultDto = await movieDetailsService.ReadAllAsync(paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

            return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest, "Id must be greater than 0.");
            }

            var movieDetailsDto = await movieDetailsService.ReadByIdAsync(id, cancellationToken);

            if (movieDetailsDto.IsNullObject)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"MovieDetails with Id {id} not found.");
            }

            return StatusCode(StatusCodes.Status200OK, movieDetailsDto);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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

            var paginatedResultDto = await movieDetailsService.ReadByMovieIdAsync(movieId, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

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
    public async Task<IActionResult> UpdateAsync(UpdateMovieDetailsDto updateMovieDetailsDto)
    {
        var cancellationToken = new CancellationTokenSource().Token;

        try
        {
            if (updateMovieDetailsDto == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await updateMovieDetailsDtoValidator.ValidateAsync(updateMovieDetailsDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var exists = await movieDetailsService.ExistsAsync(updateMovieDetailsDto.Id, cancellationToken);

            if (!exists)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"MovieDetails with Id {updateMovieDetailsDto.Id} not found.");
            }

            await movieDetailsService.UpdateAsync(updateMovieDetailsDto, cancellationToken);

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await updateMovieDetailsBudgetDtoValidator.ValidateAsync(updateMovieDetailsBudgetDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var exists = await movieDetailsService.ExistsAsync(updateMovieDetailsBudgetDto.Id, cancellationToken);

            if (!exists)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"MovieDetails with Id {updateMovieDetailsBudgetDto.Id} not found.");
            }

            await movieDetailsService.UpdateBudgetAsync(updateMovieDetailsBudgetDto, cancellationToken);

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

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
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var validationResult = await updateMovieDetailsSynopsisDtoValidator.ValidateAsync(updateMovieDetailsSynopsisDto);

            if (!validationResult.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            }

            var exists = await movieDetailsService.ExistsAsync(updateMovieDetailsSynopsisDto.Id, cancellationToken);

            if (!exists)
            {
                return StatusCode(StatusCodes.Status404NotFound, $"MovieDetails with Id {updateMovieDetailsSynopsisDto.Id} not found.");
            }

            await movieDetailsService.UpdateSynopsisAsync(updateMovieDetailsSynopsisDto, cancellationToken);

            return StatusCode(StatusCodes.Status204NoContent);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }
}
