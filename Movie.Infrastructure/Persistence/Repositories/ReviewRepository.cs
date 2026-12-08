using Microsoft.EntityFrameworkCore;
using Movie.Application.Dtos.Common;
using Movie.Application.Interfaces.Persistence;
using Movie.Domain.Entities;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class ReviewRepository(MovieDbContext movieDbContext) : RepositoryBase<Review>(movieDbContext), IReviewRepository
    {
        public async Task<int> CountByMovieIdAsync(int movieId, CancellationToken cancellationToken)
        {
            var count = await movieDbContext
                .Set<Review>()
                .AsNoTracking()
                .Where(review => review.MovieId == movieId)
                .CountAsync(cancellationToken);

            return count;
        }

        public async Task<PaginationResponseDto<Review>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var reviews = movieDbContext
                .Set<Review>()
                .AsNoTracking()
                .Include(review => review.Movie)
                .Where(review => review.MovieId == movieId);

            var totalCount = await reviews.CountAsync(cancellationToken);
            var paginatedReviews = await reviews.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginationResponseDto<Review>(paginatedReviews, pageIndex, pageSize, totalCount);
        }

        public async Task<PaginationResponseDto<Review>> ReadByReviewerNameAsync(string reviewName, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            var reviews = movieDbContext
                .Set<Review>()
                .AsNoTracking()
                .Where(review => EF.Functions.Like(review.ReviewerName, $"{reviewName}"));

            var totalCount = await reviews.CountAsync(cancellationToken);
            var paginatedReviews = await reviews.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PaginationResponseDto<Review>(paginatedReviews, pageIndex, pageSize, totalCount);
        }
    }
}
