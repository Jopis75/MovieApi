using Movie.Domain.Entities;

namespace Movie.Application.Interfaces.Persistence
{
    public interface IReviewRepository : IRepositoryBase<Review>
    {
        Task<IEnumerable<Review>> ReadByReviewerNameAsync(string reviewName, CancellationToken cancellationToken);
    }
}
