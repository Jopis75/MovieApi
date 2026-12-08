using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Reviews;

namespace Movie.Application.Services.Interfaces
{
    public interface IReviewService
    {
        Task<ReviewDto> CreateAsync(CreateReviewDto createReviewDto, CancellationToken cancellationToken);

        Task<ReviewDto> DeleteAsync(int id, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

        Task<IEnumerable<ReviewDto>> ReadAllAsync(CancellationToken cancellationToken);

        Task<ReviewDto> ReadByIdAsync(int id, CancellationToken cancellationToken);

        Task<PaginationResponseDto<ReviewDto>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<PaginationResponseDto<ReviewDto>> ReadByReviewerNameAsync(string reviewerName, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<ReviewDto> UpdateAsync(UpdateReviewDto updateReviewDto, CancellationToken cancellationToken);
    }
}
