using Microsoft.EntityFrameworkCore;
using Movie.Application.Interfaces.Persistence;
using Movie.Domain.Entities;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class MovieActorRepository(MovieDbContext movieDbContext) : RepositoryBase<MovieActor>(movieDbContext), IMovieActorRepository
    {
        public async Task<IEnumerable<MovieActor>> ReadByActorIdAsync(int actorId, CancellationToken cancellationToken)
        {
            var movieActors = await movieDbContext
                .Set<MovieActor>()
                .AsNoTracking()
                .Where(movieActor => movieActor.ActorId == actorId)
                .ToListAsync(cancellationToken);

            return movieActors;
        }
    }
}
