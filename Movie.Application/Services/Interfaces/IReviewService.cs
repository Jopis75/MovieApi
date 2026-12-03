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

        Task<IEnumerable<ReviewDto>> ReadByReviewerNameAsync(string reviewerName, CancellationToken cancellationToken);

        Task<ReviewDto> UpdateAsync(UpdateReviewDto updateReviewDto, CancellationToken cancellationToken);
    }
}
