using Movie.Application.Dtos.Common;
using Movie.Domain.Entities;

namespace Movie.Application.Interfaces.Persistence
{
    public interface IReviewRepository : IRepositoryBase<Review>
    {
        Task<int> CountByMovieIdAsync(int movieId, CancellationToken cancellationToken);

        Task<PaginationResponseDto<Review>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<PaginationResponseDto<Review>> ReadByReviewerNameAsync(string reviewName, int pageIndex, int pageSize, CancellationToken cancellationToken);
    }
}
