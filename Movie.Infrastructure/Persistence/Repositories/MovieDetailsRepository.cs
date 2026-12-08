using Microsoft.EntityFrameworkCore;
using Movie.Application.Dtos.Common;
using Movie.Application.Interfaces.Persistence;
using Movie.Domain.Entities;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class MovieDetailsRepository(MovieDbContext movieDbContext) : RepositoryBase<MovieDetails>(movieDbContext), IMovieDetailsRepository
    {
        public async Task<PaginatedResultDto<MovieDetails>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var movieDetails = movieDbContext
                .Set<MovieDetails>()
                .AsNoTracking();

            var totalCount = await movieDetails.CountAsync(cancellationToken);
            var paginatedMovieDetails = await movieDetails.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginatedResultDto<MovieDetails>(paginatedMovieDetails, pageIndex, pageSize, totalCount);
        }

        public async Task<PaginatedResultDto<MovieDetails>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var movieDetails = movieDbContext
                .Set<MovieDetails>()
                .AsNoTracking()
                .Include(movieDetails => movieDetails.Movie)
                .Where(movieDetails => movieDetails.Movie.Id == movieId);

            var totalCount = await movieDetails.CountAsync(cancellationToken);
            var paginatedMovieDetails = await movieDetails.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginatedResultDto<MovieDetails>(paginatedMovieDetails, pageIndex, pageSize, totalCount);
        }
    }
}
