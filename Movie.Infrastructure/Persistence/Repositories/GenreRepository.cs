using Microsoft.EntityFrameworkCore;
using Movie.Application.Dtos.Common;
using Movie.Application.Interfaces.Persistence;
using Movie.Domain.Entities;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class GenreRepository(MovieDbContext movieDbContext) : RepositoryBase<Genre>(movieDbContext), IGenreRepository
    {
        public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
        {
            var exists = await movieDbContext
                .Set<Genre>()
                .AsNoTracking()
                .AnyAsync(genre => EF.Functions.Like(genre.Name, $"{name}"), cancellationToken);

            return exists;
        }

        public async Task<bool> ExistsByNameAsync(int id, string name, CancellationToken cancellationToken)
        {
            var exists = await movieDbContext
                .Set<Genre>()
                .AsNoTracking()
                .AnyAsync(genre => genre.Id != id && EF.Functions.Like(genre.Name, $"{name}"), cancellationToken);

            return exists;
        }

        public async Task<PaginationResponseDto<Genre>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var genres = movieDbContext
                .Set<Genre>()
                .AsNoTracking();

            var totalCount = await genres.CountAsync(cancellationToken);
            var paginatedGenres = await genres.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginationResponseDto<Genre>(paginatedGenres, pageIndex, pageSize, totalCount);
        }

        public async Task<PaginationResponseDto<Genre>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var genres = movieDbContext
                .Set<Genre>()
                .AsNoTracking()
                .Include(genre => genre.MovieGenres)
                .Where(genre => genre.MovieGenres.Any(movieGenre => movieGenre.MovieId == movieId));

            var totalCount = await genres.CountAsync(cancellationToken);
            var paginatedGenres = await genres.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginationResponseDto<Genre>(paginatedGenres, pageIndex, pageSize, totalCount);
        }
    }
}
