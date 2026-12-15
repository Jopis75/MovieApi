using Microsoft.EntityFrameworkCore;
using Movie.Application.Dtos.Common;
using Movie.Application.Interfaces.Persistence;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class MovieRepository(MovieDbContext movieDbContext) : RepositoryBase<Movie.Domain.Entities.Movie>(movieDbContext), IMovieRepository
    {
        public async Task<bool> ExistsByTitleAsync(string title, CancellationToken cancellationToken)
        {
            var exists = await movieDbContext
                .Set<Movie.Domain.Entities.Movie>()
                .AsNoTracking()
                .AnyAsync(movie => EF.Functions.Like(movie.Title, $"{title}"), cancellationToken);

            return exists;
        }

        public async Task<bool> ExistsByTitleAsync(int id, string title, CancellationToken cancellationToken)
        {
            var exists = await movieDbContext
                .Set<Movie.Domain.Entities.Movie>()
                .AsNoTracking()
                .AnyAsync(movie => movie.Id != id && EF.Functions.Like(movie.Title, $"{title}"), cancellationToken);

            return exists;
        }

        public async Task<PaginationResponseDto<Movie.Domain.Entities.Movie>> ReadAllDetailAsync(int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var movies = movieDbContext
                .Set<Movie.Domain.Entities.Movie>()
                .AsNoTracking()
                .Include(movie => movie.MovieDetails)
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .Include(movie => movie.MovieActors)
                    .ThenInclude(movieActor => movieActor.Actor)
                .Include(movie => movie.Reviews);

            var totalCount = await movies.CountAsync(cancellationToken);
            var paginatedMovies = await movies.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginationResponseDto<Domain.Entities.Movie>(paginatedMovies, pageIndex, pageSize, totalCount);
        }

        public async Task<PaginationResponseDto<Domain.Entities.Movie>> ReadByActorNameAndGenreNameDetailAsync(string actorName, string genreName, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var movies = movieDbContext
                .Set<Movie.Domain.Entities.Movie>()
                .AsNoTracking()
                .Include(movie => movie.MovieDetails)
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .Include(movie => movie.MovieActors)
                    .ThenInclude(movieActor => movieActor.Actor)
                .Include(movie => movie.Reviews)
                .Where(movie => movie
                    .MovieActors
                    .Any(movieActor => movieActor.Actor != null
                        && movieActor.Actor.Name != null
                        && EF.Functions.Like(movieActor.Actor.Name, $"{actorName}"))
                    && movie
                    .MovieGenres
                    .Any(movieGenre => movieGenre.Genre != null
                        && movieGenre.Genre.Name != null
                        && EF.Functions.Like(movieGenre.Genre.Name, $"{genreName}")));

            var totalCount = await movies.CountAsync(cancellationToken);
            var paginatedMovies = await movies.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginationResponseDto<Domain.Entities.Movie>(paginatedMovies, pageIndex, pageSize, totalCount); 
        }

        public async Task<PaginationResponseDto<Domain.Entities.Movie>> ReadByActorNameDetailAsync(string actorName, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var movies = movieDbContext
                .Set<Movie.Domain.Entities.Movie>()
                .AsNoTracking()
                .Include(movie => movie.MovieDetails)
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .Include(movie => movie.MovieActors)
                    .ThenInclude(movieActor => movieActor.Actor)
                .Include(movie => movie.Reviews)
                .Where(movie => movie
                    .MovieActors
                    .Any(movieActor => movieActor.Actor != null
                        && movieActor.Actor.Name != null
                        && EF.Functions.Like(movieActor.Actor.Name, $"{actorName}")));

            var totalCount = await movies.CountAsync(cancellationToken);
            var paginatedMovies = await movies.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginationResponseDto<Domain.Entities.Movie>(paginatedMovies, pageIndex, pageSize, totalCount);
        }

        public async Task<PaginationResponseDto<Domain.Entities.Movie>> ReadByGenreNameDetailAsync(string genreName, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var movies = movieDbContext
                .Set<Movie.Domain.Entities.Movie>()
                .AsNoTracking()
                .Include(movie => movie.MovieDetails)
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .Include(movie => movie.MovieActors)
                    .ThenInclude(movieActor => movieActor.Actor)
                .Include(movie => movie.Reviews)
                .Where(movie => movie
                    .MovieGenres
                    .Any(movieGenre => movieGenre.Genre != null
                        && movieGenre.Genre.Name != null
                        && EF.Functions.Like(movieGenre.Genre.Name, $"{genreName}")));

            var totalCount = await movies.CountAsync(cancellationToken);
            var paginatedMovies = await movies.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginationResponseDto<Domain.Entities.Movie>(paginatedMovies, pageIndex, pageSize, totalCount);
        }

        public async Task<Movie.Domain.Entities.Movie> ReadByIdDetailAsync(int id, CancellationToken cancellationToken)
        {
            var movie = await movieDbContext
                .Set<Movie.Domain.Entities.Movie>()
                .AsNoTracking()
                .Include(movie => movie.MovieDetails)
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .Include(movie => movie.MovieActors)
                    .ThenInclude(movieActor => movieActor.Actor)
                .Include(movie => movie.Reviews)
                .Where(movie => movie.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            if (movie == null)
            {
                return NullObject;
            }

            return movie;
        }

        public async Task<PaginationResponseDto<Domain.Entities.Movie>> ReadByReviewerNameDetailAsync(string reviewerName, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var movies = movieDbContext
                .Set<Movie.Domain.Entities.Movie>()
                .AsNoTracking()
                .Include(movie => movie.MovieDetails)
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .Include(movie => movie.MovieActors)
                    .ThenInclude(movieActor => movieActor.Actor)
                .Include(movie => movie.Reviews)
                .Where(movie => movie
                    .Reviews
                    .Any(review => review.ReviewerName != null
                        && EF.Functions.Like(review.ReviewerName, $"{reviewerName}")));

            var totalCount = await movies.CountAsync(cancellationToken);
            var paginatedMovies = await movies.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginationResponseDto<Domain.Entities.Movie>(paginatedMovies, pageIndex, pageSize, totalCount);
        }

        public async Task<PaginationResponseDto<Domain.Entities.Movie>> ReadByYearInclusiveBetweenAsync(int fromYear, int toYear, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var movies = movieDbContext
                .Set<Movie.Domain.Entities.Movie>()
                .AsNoTracking()
                .Include(movie => movie.MovieDetails)
                .Include(movie => movie.MovieGenres)
                    .ThenInclude(movieGenre => movieGenre.Genre)
                .Include(movie => movie.MovieActors)
                    .ThenInclude(movieActor => movieActor.Actor)
                .Include(movie => movie.Reviews)
                .Where(movie => movie.Year >= fromYear && movie.Year <= toYear);

            var totalCount = await movies.CountAsync(cancellationToken);
            var paginatedMovies = await movies.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginationResponseDto<Domain.Entities.Movie>(paginatedMovies, pageIndex, pageSize, totalCount);
        }
    }
}
