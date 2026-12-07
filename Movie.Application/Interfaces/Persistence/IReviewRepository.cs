using Movie.Domain.Entities;

namespace Movie.Application.Interfaces.Persistence
{
    public interface IReviewRepository : IRepositoryBase<Review>
    {
        Task<int> CountByMovieIdAsync(int movieId, CancellationToken cancellationToken);

        Task<IEnumerable<Review>> ReadByMovieIdAsync(int movieId, CancellationToken cancellationToken);

        Task<IEnumerable<Review>> ReadByReviewerNameAsync(string reviewName, CancellationToken cancellationToken);
    }
}
