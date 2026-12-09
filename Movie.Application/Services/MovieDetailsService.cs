using AutoMapper;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.MovieDetails;
using Movie.Application.Dtos.Movies;
using Movie.Application.Interfaces.Persistence;
using Movie.Application.Services.Interfaces;
using Movie.Domain.Entities;

namespace Movie.Application.Services
{
    public class MovieDetailsService(IUnitOfWork unitOfWork, IMapper mapper) : IMovieDetailsService
    {
        public async Task<MovieDetailsDto> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var movieDetails = await unitOfWork.MovieDetailsRepository.ReadByIdAsync(id, cancellationToken);
                var deletedMovieDetails = await unitOfWork.MovieDetailsRepository.DeleteAsync(movieDetails, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<MovieDetailsDto>(deletedMovieDetails);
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
                var exists = await unitOfWork.MovieDetailsRepository.ExistsAsync(id, cancellationToken);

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

        public async Task<IEnumerable<MovieDetailsDto>> ReadAllAsync(CancellationToken cancellationToken)
        {
            try
            {
                var movieDetails = await unitOfWork.MovieDetailsRepository.ReadAllAsync(cancellationToken);

                return movieDetails.Select(mapper.Map<MovieDetailsDto>);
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

        public async Task<PaginationResponseDto<MovieDetailsDto>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);

                var paginationResponseDto = await unitOfWork.MovieDetailsRepository.ReadAllAsync(pageIndex, pageSize, cancellationToken);
                var movieDetailsDtos = paginationResponseDto.Items.Select(mapper.Map<MovieDetailsDto>);

                return new PaginationResponseDto<MovieDetailsDto>(movieDetailsDtos, paginationResponseDto.PageIndex, paginationResponseDto.PageSize, paginationResponseDto.TotalCount);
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

        public async Task<MovieDetailsDto> ReadByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var movieDetails = await unitOfWork.MovieDetailsRepository.ReadByIdAsync(id, cancellationToken);

                return mapper.Map<MovieDetailsDto>(movieDetails);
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

        public async Task<PaginationResponseDto<MovieDetailsDto>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);

                var paginationResponseDto = await unitOfWork.MovieDetailsRepository.ReadByMovieIdAsync(movieId, pageIndex, pageSize, cancellationToken);
                var movieDetailsDtos = paginationResponseDto.Items.Select(mapper.Map<MovieDetailsDto>);

                return new PaginationResponseDto<MovieDetailsDto>(movieDetailsDtos, paginationResponseDto.PageIndex, paginationResponseDto.PageSize, paginationResponseDto.TotalCount);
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

        public async Task<MovieDetailsDto> UpdateAsync(UpdateMovieDetailsDto updateMovieDetailsDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var movieDetails = mapper.Map<MovieDetails>(updateMovieDetailsDto);
                var updatedMovieDetails = await unitOfWork.MovieDetailsRepository.UpdateAsync(movieDetails, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<MovieDetailsDto>(updatedMovieDetails);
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

        public async Task<MovieDetailsDto> UpdateBudgetAsync(UpdateMovieDetailsBudgetDto updateMovieDetailsBudgetDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var movieDetails = await unitOfWork.MovieDetailsRepository.ReadByIdAsync(updateMovieDetailsBudgetDto.Id, cancellationToken);
                movieDetails.Budget = updateMovieDetailsBudgetDto.Budget;
                var updatedMovieDetails = await unitOfWork.MovieDetailsRepository.UpdateAsync(movieDetails, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<MovieDetailsDto>(updatedMovieDetails);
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

        public async Task<MovieDetailsDto> UpdateSynopsisAsync(UpdateMovieDetailsSynopsisDto updateMovieDetailsSynopsisDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var movieDetails = await unitOfWork.MovieDetailsRepository.ReadByIdAsync(updateMovieDetailsSynopsisDto.Id, cancellationToken);
                movieDetails.Synopsis = updateMovieDetailsSynopsisDto.Synopsis;
                var updatedMovieDetails = await unitOfWork.MovieDetailsRepository.UpdateAsync(movieDetails, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<MovieDetailsDto>(updatedMovieDetails);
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
