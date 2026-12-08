using AutoMapper;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Genres;
using Movie.Application.Dtos.Reviews;
using Movie.Application.Interfaces.Persistence;
using Movie.Application.Services.Interfaces;
using Movie.Domain.Entities;

namespace Movie.Application.Services
{
    public class ReviewService(IUnitOfWork unitOfWork, IMapper mapper) : IReviewService
    {
        public async Task<ReviewDto> CreateAsync(CreateReviewDto createReviewDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var review = mapper.Map<Review>(createReviewDto);
                var createdReview = await unitOfWork.ReviewRepository.CreateAsync(review, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<ReviewDto>(createdReview);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        public async Task<ReviewDto> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var review = await unitOfWork.ReviewRepository.ReadByIdAsync(id, cancellationToken);
                var deletedReview = await unitOfWork.ReviewRepository.DeleteAsync(review, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<ReviewDto>(deletedReview);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var exists = await unitOfWork.ReviewRepository.ExistsAsync(id, cancellationToken);

                return exists;
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                throw;
            }
        }

        public async Task<IEnumerable<ReviewDto>> ReadAllAsync(CancellationToken cancellationToken)
        {
            try
            {
                var reviews = await unitOfWork.ReviewRepository.ReadAllAsync(cancellationToken);

                return reviews.Select(mapper.Map<ReviewDto>);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                throw;
            }
        }

        public async Task<ReviewDto> ReadByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var review = await unitOfWork.ReviewRepository.ReadByIdAsync(id, cancellationToken);

                return mapper.Map<ReviewDto>(review);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                throw;
            }
        }

        public async Task<PaginationResponseDto<ReviewDto>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);

                var paginationResponseDto = await unitOfWork.ReviewRepository.ReadByMovieIdAsync(movieId, pageIndex, pageSize, cancellationToken);
                var reviewDtos = paginationResponseDto.Items.Select(mapper.Map<ReviewDto>);

                return new PaginationResponseDto<ReviewDto>(reviewDtos, paginationResponseDto.PageIndex, paginationResponseDto.PageSize, paginationResponseDto.TotalCount);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                throw;
            }
        }

        public async Task<PaginationResponseDto<ReviewDto>> ReadByReviewerNameAsync(string reviewerName, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);

                var paginationResponseDto = await unitOfWork.ReviewRepository.ReadByReviewerNameAsync(reviewerName, pageIndex, pageSize, cancellationToken);
                var reviewDtos = paginationResponseDto.Items.Select(mapper.Map<ReviewDto>);

                return new PaginationResponseDto<ReviewDto>(reviewDtos, paginationResponseDto.PageIndex, paginationResponseDto.PageSize, paginationResponseDto.TotalCount);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                throw;
            }
        }

        public async Task<ReviewDto> UpdateAsync(UpdateReviewDto updateReviewDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var review = mapper.Map<Review>(updateReviewDto);
                var updatedReview = await unitOfWork.ReviewRepository.UpdateAsync(review, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<ReviewDto>(updatedReview);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }
    }
}
