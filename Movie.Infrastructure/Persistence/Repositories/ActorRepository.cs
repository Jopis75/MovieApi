using Microsoft.EntityFrameworkCore;
using Movie.Application.Dtos.Common;
using Movie.Application.Interfaces.Persistence;
using Movie.Domain.Entities;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class ActorRepository(MovieDbContext movieDbContext) : RepositoryBase<Actor>(movieDbContext), IActorRepository
    {
        public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
        {
            var exists = await movieDbContext
                .Set<Actor>()
                .AsNoTracking()
                .AnyAsync(actor => EF.Functions.Like(actor.Name, $"{name}"), cancellationToken);

            return exists;
        }

        public async Task<bool> ExistsByNameAsync(int id, string name, CancellationToken cancellationToken)
        {
            var exists = await movieDbContext
                .Set<Actor>()
                .AsNoTracking()
                .AnyAsync(actor => actor.Id != id && EF.Functions.Like(actor.Name, $"{name}"), cancellationToken);

            return exists;
        }

        public async Task<PaginationResponseDto<Actor>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var actors = movieDbContext
                .Set<Actor>()
                .AsNoTracking();

            var totalCount = await actors.CountAsync(cancellationToken);
            var paginatedActors = await actors.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginationResponseDto<Actor>(paginatedActors, pageIndex, pageSize, totalCount);
        }

        public async Task<PaginationResponseDto<Actor>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var actors = movieDbContext
                .Set<Actor>()
                .AsNoTracking()
                .Include(actor => actor.MovieActors)
                .Where(actor => actor.MovieActors.Any(movieActor => movieActor.MovieId == movieId));

            var totalCount = await actors.CountAsync(cancellationToken);
            var paginatedActors = await actors.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginationResponseDto<Actor>(paginatedActors, pageIndex, pageSize, totalCount);
        }
    }
}
