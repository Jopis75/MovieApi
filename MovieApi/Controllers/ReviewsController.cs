using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Reviews;
using Movie.Application.Services.Interfaces;

namespace MovieApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController(IReviewService reviewService) : ControllerBase
    {
        [HttpPost]
        [Route("CreateAsync")]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ReviewDto>> CreateAsync(CreateReviewDto createReviewDto)
        {
            //try
            //{
            //    if (createReviewDto == null)
            //    {
            //        return StatusCode(StatusCodes.Status400BadRequest);
            //    }

            //    var validationResult = await createReviewDtoValidator.ValidateAsync(createReviewDto);

            //    if (!validationResult.IsValid)
            //    {
            //        return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            //    }

            //    var movieExists = await context.Movies.AnyAsync(movie => movie.Id == createReviewDto.MovieId);

            //    if (!movieExists)
            //    {
            //        return StatusCode(StatusCodes.Status404NotFound, $"MovieId {createReviewDto.MovieId} not found.");
            //    }

            //    var review = mapper.Map<Review>(createReviewDto);

            //    await context.Reviews.AddAsync(review);
            //    await context.SaveChangesAsync();

            //    return StatusCode(StatusCodes.Status201Created, mapper.Map<ReviewDto>(review));
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            //}
            throw new NotImplementedException();
        }

        [HttpDelete]
        [Route("DeleteAsync/{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            //try
            //{
            //    if (id <= 0)
            //    {
            //        return StatusCode(StatusCodes.Status400BadRequest, "id must be greater than 0.");
            //    }

            //    var review = await context.Reviews.FindAsync(id);

            //    if (review == null)
            //    {
            //        return StatusCode(StatusCodes.Status404NotFound);
            //    }

            //    context.Reviews.Remove(review);
            //    await context.SaveChangesAsync();

            //    return StatusCode(StatusCodes.Status204NoContent);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            //}
            throw new NotImplementedException();
        }

        [HttpGet]
        [Route("ReadAllAsync")]
        [ProducesResponseType(typeof(IEnumerable<ReviewWithMovieDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ReviewWithMovieDto>>> ReadAllAsync()
        {
            //try
            //{
            //    var reviews = await context
            //        .Reviews
            //        .AsNoTracking()
            //        .Include(review => review.Movie)
            //            .ThenInclude(movie => movie!.MovieDetails)
            //        .Include(review => review.Movie)
            //            .ThenInclude(movie => movie!.MovieGenres)
            //                .ThenInclude(movieGenre => movieGenre.Genre)
            //        .Include(review => review.Movie)
            //            .ThenInclude(movie => movie!.MovieActors)
            //                .ThenInclude(movieActor => movieActor.Actor)
            //        .ToListAsync();

            //    return StatusCode(StatusCodes.Status200OK, reviews.Select(mapper.Map<ReviewWithMovieDto>));
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            //}
            throw new NotImplementedException();
        }

        [HttpGet]
        [Route("ReadByIdAsync")]
        [ProducesResponseType(typeof(ReviewWithMovieDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ReviewWithMovieDto>> ReadByIdAsync(int id)
        {
            //try
            //{
            //    if (id <= 0)
            //    {
            //        return StatusCode(StatusCodes.Status400BadRequest, "id must be greater than 0.");
            //    }

            //    var review = await context
            //        .Reviews
            //        .AsNoTracking()
            //        .Include(review => review.Movie)
            //            .ThenInclude(movie => movie!.MovieDetails)
            //        .Include(review => review.Movie)
            //            .ThenInclude(movie => movie!.MovieGenres)
            //                .ThenInclude(movieGenre => movieGenre.Genre)
            //        .Include(review => review.Movie)
            //            .ThenInclude(movie => movie!.MovieActors)
            //                .ThenInclude(movieActor => movieActor.Actor)
            //        .Where(review => review.Id == id)
            //        .SingleOrDefaultAsync();

            //    if (review == null)
            //    {
            //        return StatusCode(StatusCodes.Status404NotFound);
            //    }

            //    return StatusCode(StatusCodes.Status200OK, mapper.Map<ReviewWithMovieDto>(review));
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            //}
            throw new NotImplementedException();
        }

        [HttpGet]
        [Route("ReadByReviewerNameAsync")]
        [ProducesResponseType(typeof(IEnumerable<ReviewWithMovieDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ReviewWithMovieDto>>> ReadByReviewerNameAsync(string reviewerName)
        {
            //try
            //{
            //    if (string.IsNullOrEmpty(reviewerName))
            //    {
            //        return StatusCode(StatusCodes.Status400BadRequest, "reviewerName is required.");
            //    }

            //    var reviews = await context
            //        .Reviews
            //        .AsNoTracking()
            //        .Include(review => review.Movie)
            //            .ThenInclude(movie => movie!.MovieDetails)
            //        .Include(review => review.Movie)
            //            .ThenInclude(movie => movie!.MovieGenres)
            //                .ThenInclude(movieGenre => movieGenre.Genre)
            //        .Include(review => review.Movie)
            //            .ThenInclude(movie => movie!.MovieActors)
            //                .ThenInclude(movieActor => movieActor.Actor)
            //        .Where(review => EF.Functions.Like(review.ReviewerName, $"{reviewerName}"))
            //        .ToListAsync();

            //    return StatusCode(StatusCodes.Status200OK, reviews.Select(mapper.Map<ReviewWithMovieDto>));
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            //}
            throw new NotImplementedException();
        }

        [HttpPut]
        [Route("UpdateAsync")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAsync(UpdateReviewDto updateReviewDto)
        {
            //try
            //{
            //    if (updateReviewDto == null)
            //    {
            //        return StatusCode(StatusCodes.Status400BadRequest);
            //    }

            //    var validationResult = await updateReviewDtoValidator.ValidateAsync(updateReviewDto);

            //    if (!validationResult.IsValid)
            //    {
            //        return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
            //    }

            //    var exists = await context
            //        .Reviews
            //        .AnyAsync(review => review.Id == updateReviewDto.Id);

            //    if (!exists)
            //    {
            //        return StatusCode(StatusCodes.Status404NotFound);
            //    }

            //    var review = mapper.Map<Review>(updateReviewDto);

            //    context.Reviews.Update(review);
            //    await context.SaveChangesAsync();

            //    return StatusCode(StatusCodes.Status204NoContent);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            //}
            throw new NotImplementedException();
        }
    }
}
