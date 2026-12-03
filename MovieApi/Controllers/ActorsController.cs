using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Actors;
using Movie.Application.Services.Interfaces;

[Route("api/[controller]")]
[ApiController]
public class ActorsController(IActorService actorService) : ControllerBase
{
    [HttpPost]
    [Route("CreateAsync")]
    [ProducesResponseType(typeof(ActorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ActorDto>> CreateAsync(CreateActorDto createActorDto)
    {
        //try
        //{
        //    if (createActorDto == null)
        //    {
        //        return StatusCode(StatusCodes.Status400BadRequest);
        //    }

        //    var validationResult = await createActorDtoValidator.ValidateAsync(createActorDto);

        //    if (!validationResult.IsValid)
        //    {
        //        return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
        //    }

        //    var actor = mapper.Map<Actor>(createActorDto);

        //    await context.Actors.AddAsync(actor);
        //    await context.SaveChangesAsync();

        //    return StatusCode(StatusCodes.Status201Created, mapper.Map<ActorDto>(actor));
        //}
        //catch (Exception ex)
        //{
        //    return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //}
        throw new NotImplementedException();
    }

    [HttpPost]
    [Route("CreateWithMovieAsync")]
    [ProducesResponseType(typeof(ActorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ActorDto>> CreateWithMovieAsync(CreateActorWithMovieDto createActorWithMovieDto)
    {
        //try
        //{
        //    if (createActorWithMovieDto == null)
        //    {
        //        return StatusCode(StatusCodes.Status400BadRequest);
        //    }

        //    var validationResult = await createActorWithMovieDtoValidator.ValidateAsync(createActorWithMovieDto);

        //    if (!validationResult.IsValid)
        //    {
        //        return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
        //    }

        //    var movieExists = await context.Movies.AnyAsync(movie => movie.Id == createActorWithMovieDto.MovieId);

        //    if (!movieExists)
        //    {
        //        return StatusCode(StatusCodes.Status404NotFound, $"MovieId {createActorWithMovieDto.MovieId} not found.");
        //    }

        //    var actor = mapper.Map<Actor>(createActorWithMovieDto);

        //    await context.Actors.AddAsync(actor);
        //    await context.SaveChangesAsync();

        //    var movieActor = mapper.Map<MovieActor>(createActorWithMovieDto);
        //    movieActor.ActorId = actor.Id;

        //    await context.MovieActors.AddAsync(movieActor);
        //    await context.SaveChangesAsync();

        //    return StatusCode(StatusCodes.Status201Created, mapper.Map<ActorDto>(actor));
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

        //    var actor = await context.Actors.FindAsync(id);

        //    if (actor == null)
        //    {
        //        return StatusCode(StatusCodes.Status404NotFound);
        //    }

        //    var movieActors = await context
        //        .MovieActors
        //        .Where(movieActor => movieActor.ActorId == actor.Id)
        //        .ToListAsync();

        //    context.MovieActors.RemoveRange(movieActors);
        //    await context.SaveChangesAsync();

        //    context.Actors.Remove(actor);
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
    [ProducesResponseType(typeof(IEnumerable<ActorWithMoviesDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<ActorWithMoviesDto>>> ReadAllAsync()
    {
        //try
        //{
        //    var actors = await context
        //        .Actors
        //        .AsNoTracking()
        //        .Include(actor => actor.MovieActors)
        //            .ThenInclude(movieActor => movieActor.Movie)
        //                .ThenInclude(movie => movie!.MovieDetails)
        //        .Include(actor => actor.MovieActors)
        //            .ThenInclude(movieActor => movieActor.Movie)
        //                .ThenInclude(movie => movie!.MovieGenres)
        //                    .ThenInclude(movieGenre => movieGenre.Genre)
        //        .Include(actor => actor.MovieActors)
        //            .ThenInclude(movieActor => movieActor.Movie)
        //                .ThenInclude(movie => movie!.Reviews)
        //        .ToListAsync();

        //    return StatusCode(StatusCodes.Status200OK, actors.Select(mapper.Map<ActorWithMoviesDto>));
        //}
        //catch (Exception ex)
        //{
        //    return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //}
        throw new NotImplementedException();
    }

    [HttpGet]
    [Route("ReadByIdAsync")]
    [ProducesResponseType(typeof(ActorWithMoviesDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ActorWithMoviesDto>> ReadByIdAsync(int id)
    {
        //try
        //{
        //    if (id <= 0)
        //    {
        //        return StatusCode(StatusCodes.Status400BadRequest, "id must be greater than 0.");
        //    }

        //    var actor = await context
        //        .Actors
        //        .AsNoTracking()
        //        .Include(actor => actor.MovieActors)
        //            .ThenInclude(movieActor => movieActor.Movie)
        //                .ThenInclude(movie => movie!.MovieDetails)
        //        .Include(actor => actor.MovieActors)
        //            .ThenInclude(movieActor => movieActor.Movie)
        //                .ThenInclude(movie => movie!.MovieGenres)
        //                    .ThenInclude(movieGenre => movieGenre.Genre)
        //        .Include(actor => actor.MovieActors)
        //            .ThenInclude(movieActor => movieActor.Movie)
        //                .ThenInclude(movie => movie!.Reviews)
        //        .Where(actor => actor.Id == id)
        //        .SingleOrDefaultAsync();

        //    if (actor == null)
        //    {
        //        return StatusCode(StatusCodes.Status404NotFound);
        //    }

        //    return StatusCode(StatusCodes.Status200OK, mapper.Map<ActorWithMoviesDto>(actor));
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
    public async Task<IActionResult> UpdateAsync(UpdateActorDto updateActorDto)
    {
        //try
        //{
        //    if (updateActorDto == null)
        //    {
        //        return StatusCode(StatusCodes.Status400BadRequest);
        //    }

        //    var validationResult = await updateActorDtoValidator.ValidateAsync(updateActorDto);

        //    if (!validationResult.IsValid)
        //    {
        //        return StatusCode(StatusCodes.Status400BadRequest, validationResult.Errors);
        //    }

        //    var exists = await context
        //        .Actors
        //        .AnyAsync(actor => actor.Id == updateActorDto.Id);

        //    if (!exists)
        //    {
        //        return StatusCode(StatusCodes.Status404NotFound);
        //    }

        //    var actor = mapper.Map<Actor>(updateActorDto);

        //    context.Actors.Update(actor);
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
