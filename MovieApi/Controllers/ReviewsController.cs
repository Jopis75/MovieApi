using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Reviews;
using Movie.Application.Services.Interfaces;

namespace MovieApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController(
        IReviewService reviewService,
        IMovieService movieService,
        IValidator<CreateReviewDto> createReviewDtoValidator,
        IValidator<UpdateReviewDto> updateReviewDtoValidator) : ControllerBase
    {
        [HttpPost]
        [Route("CreateAsync")]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ReviewDto>> CreateAsync(CreateReviewDto createReviewDto)
        {
            try
            {
                var cancellationToken = new CancellationTokenSource().Token;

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
            try
            {
                var cancellationToken = new CancellationTokenSource().Token;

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
        [ProducesResponseType(typeof(IEnumerable<ReviewWithMovieDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ReviewWithMovieDto>>> ReadAllAsync()
        {
            try
            {
                var cancellationToken = new CancellationTokenSource().Token;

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
        [ProducesResponseType(typeof(ReviewWithMovieDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ReviewWithMovieDto>> ReadByIdAsync(int id)
        {
            try
            {
                var cancellationToken = new CancellationTokenSource().Token;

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
        [Route("ReadByReviewerNameAsync")]
        [ProducesResponseType(typeof(IEnumerable<ReviewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> ReadByReviewerNameAsync(string reviewerName)
        {
            try
            {
                var cancellationToken = new CancellationTokenSource().Token;

                if (string.IsNullOrEmpty(reviewerName))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "ReviewerName is required.");
                }

                var reviewDtos = await reviewService.ReadByReviewerNameAsync(reviewerName, cancellationToken);

                return StatusCode(StatusCodes.Status200OK, reviewDtos);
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
            try
            {
                var cancellationToken = new CancellationTokenSource().Token;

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
