using Microsoft.EntityFrameworkCore;
using Movie.Application.Interfaces.Persistence;
using Movie.Domain.Entities;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class ReviewRepository(MovieDbContext movieDbContext) : RepositoryBase<Review>(movieDbContext), IReviewRepository
    {
        public async Task<IEnumerable<Review>> ReadByReviewerNameAsync(string reviewName, CancellationToken cancellationToken)
        {
            var reviews = await movieDbContext
                .Set<Review>()
                .AsNoTracking()
                .Where(review => EF.Functions.Like(review.ReviewerName, $"{reviewName}"))
                .ToListAsync(cancellationToken);

            return reviews;
        }
    }
}
