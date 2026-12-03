using Microsoft.EntityFrameworkCore;
using Movie.Application.Interfaces.Persistence;
using Movie.Domain.Entities;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class MovieGenreRepository(MovieDbContext movieDbContext) : RepositoryBase<MovieGenre>(movieDbContext), IMovieGenreRepository
    {
        public async Task<IEnumerable<MovieGenre>> ReadByGenreIdAsync(int genreId, CancellationToken cancellationToken)
        {
            var movieGenres = await movieDbContext
                .Set<MovieGenre>()
                .AsNoTracking()
                .Where(movieGenre => movieGenre.GenreId == genreId)
                .ToListAsync(cancellationToken);

            return movieGenres;
        }

        public async Task<IEnumerable<MovieGenre>> ReadByMovieIdAsync(int movieId, CancellationToken cancellationToken)
        {
            var movieGenres = await movieDbContext
                .Set<MovieGenre>()
                .AsNoTracking()
                .Where(movieGenre => movieGenre.MovieId == movieId)
                .ToListAsync(cancellationToken);

            return movieGenres;
        }
    }
}
