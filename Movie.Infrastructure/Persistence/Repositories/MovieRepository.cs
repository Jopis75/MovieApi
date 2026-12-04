using Microsoft.EntityFrameworkCore;
using Movie.Application.Interfaces.Persistence;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class MovieRepository(MovieDbContext movieDbContext) : RepositoryBase<Movie.Domain.Entities.Movie>(movieDbContext), IMovieRepository
    {
        public async Task<IEnumerable<Domain.Entities.Movie>> ReadByActorNameAndGenreNameAsync(string actorName, string genreName, CancellationToken cancellationToken)
        {
            var movies = await movieDbContext
                .Movies
                .AsNoTracking()
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .Include(movie => movie.MovieActors)
                    .ThenInclude(movieActor => movieActor.Actor)
                .Where(movie => movie
                    .MovieActors
                    .Any(movieActor => movieActor.Actor != null
                        && movieActor.Actor.Name != null
                        && EF.Functions.Like(movieActor.Actor.Name, $"{actorName}"))
                    && movie
                    .MovieGenres
                    .Any(movieGenre => movieGenre.Genre != null
                        && movieGenre.Genre.Name != null
                        && EF.Functions.Like(movieGenre.Genre.Name, $"{genreName}")))
                .ToListAsync(cancellationToken);

            return movies;
        }

        public async Task<IEnumerable<Domain.Entities.Movie>> ReadByActorNameAsync(string actorName, CancellationToken cancellationToken)
        {
            var movies = await movieDbContext
                .Set<Movie.Domain.Entities.Movie>()
                .AsNoTracking()
                .Include(movie => movie.MovieActors)
                    .ThenInclude(movieActor => movieActor.Actor)
                .Where(movie => movie
                    .MovieActors
                    .Any(movieActor => movieActor.Actor != null
                        && movieActor.Actor.Name != null
                        && EF.Functions.Like(movieActor.Actor.Name, $"{actorName}")))
                .ToListAsync(cancellationToken);

            return movies;
        }

        public async Task<IEnumerable<Domain.Entities.Movie>> ReadByGenreNameAsync(string genreName, CancellationToken cancellationToken)
        {
            var movies = await movieDbContext
                .Set<Movie.Domain.Entities.Movie>()
                .AsNoTracking()
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .Where(movie => movie
                    .MovieGenres
                    .Any(movieGenre => movieGenre.Genre != null
                        && movieGenre.Genre.Name != null
                        && EF.Functions.Like(movieGenre.Genre.Name, $"{genreName}")))
                .ToListAsync(cancellationToken);

            return movies;
        }

        public async Task<IEnumerable<Domain.Entities.Movie>> ReadByReviewerNameAsync(string reviewerName, CancellationToken cancellationToken)
        {
            var movies = await movieDbContext
                .Set<Movie.Domain.Entities.Movie>()
                .AsNoTracking()
                .Include(movie => movie.Reviews)
                .Where(movie => movie
                    .Reviews
                    .Any(review => review.ReviewerName != null
                        && EF.Functions.Like(review.ReviewerName, $"{reviewerName}")))
                .ToListAsync(cancellationToken);

            return movies;
        }
    }
}
