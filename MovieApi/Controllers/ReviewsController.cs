using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Reviews;
using Movie.Application.Services.Interfaces;

namespace MovieApi.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [Asp.Versioning.ApiVersion("1.0")]
    [Asp.Versioning.ApiVersion("2.0")]
    [ApiController]
    public class ReviewsController(
        IReviewService reviewService,
        IMovieService movieService,
        IValidator<CreateReviewDto> createReviewDtoValidator,
        IValidator<UpdateReviewDto> updateReviewDtoValidator,
        IValidator<PaginationRequestDto> paginationRequestDtoValidator) : ControllerBase
    {
        [HttpPost]
        [Route("CreateAsync")]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ReviewDto>> CreateAsync(CreateReviewDto createReviewDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (createReviewDto == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await createReviewDtoValidator.ValidateAsync(createReviewDto);

                if (!validationResult.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var movieExists = await movieService.ExistsAsync(createReviewDto.MovieId, cancellationToken);

                if (!movieExists)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Movie with Id {createReviewDto.MovieId} not found.");
                }

                var reviewDto = await reviewService.CreateAsync(createReviewDto, cancellationToken);

                return StatusCode(StatusCodes.Status201Created, reviewDto);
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

                var exists = await reviewService.ExistsAsync(id, cancellationToken);

                if (!exists)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Review with Id {id} not found.");
                }

                await reviewService.DeleteAsync(id, cancellationToken);

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("ReadAllAsync")]
        [ProducesResponseType(typeof(IEnumerable<ReviewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> ReadAllAsync()
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                var reviewDtos = await reviewService.ReadAllAsync(cancellationToken);

                return StatusCode(StatusCodes.Status200OK, reviewDtos);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("ReadByIdAsync")]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ReviewDto>> ReadByIdAsync(int id)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (id <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Id must be greater than 0.");
                }

                var reviewDto = await reviewService.ReadByIdAsync(id, cancellationToken);

                if (reviewDto.IsNullObject)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Review with Id {id} not found.");
                }

                return StatusCode(StatusCodes.Status200OK, reviewDto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("ReadByMovieIdAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<ReviewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<ReviewDto>>> ReadByMovieIdAsync(int movieId, [FromQuery] PaginationRequestDto paginationRequestDto)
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

                var paginatedResultDto = await reviewService.ReadByMovieIdAsync(movieId, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, paginatedResultDto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("ReadByReviewerNameAsync")]
        [ProducesResponseType(typeof(PaginationResponseDto<ReviewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PaginationResponseDto<ReviewDto>>> ReadByReviewerNameAsync(string reviewerName, [FromQuery] PaginationRequestDto paginationRequestDto)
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

                var paginatedResultDto = await reviewService.ReadByReviewerNameAsync(reviewerName, paginationRequestDto.PageIndex, paginationRequestDto.PageSize, cancellationToken);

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
        public async Task<IActionResult> UpdateAsync(UpdateReviewDto updateReviewDto)
        {
            var cancellationToken = new CancellationTokenSource().Token;

            try
            {
                if (updateReviewDto == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var validationResult = await updateReviewDtoValidator.ValidateAsync(updateReviewDto);

                if (!validationResult.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
                }

                var exists = await reviewService.ExistsAsync(updateReviewDto.Id, cancellationToken);

                if (!exists)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Review with Id {updateReviewDto.Id} not found.");
                }

                await reviewService.UpdateAsync(updateReviewDto, cancellationToken);

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
