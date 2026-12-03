using AutoMapper;
using Movie.Application.Dtos.Movies;
using Movie.Application.Interfaces.Persistence;
using Movie.Application.Services.Interfaces;

namespace Movie.Application.Services
{
    public class MovieService(IUnitOfWork unitOfWork, IMapper mapper) : IMovieService
    {
        public async Task<MovieDto> CreateAsync(CreateMovieDto createMovieDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                throw new NotImplementedException();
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

        public async Task<MovieDto> CreateWithMovieDetailsAsync(CreateMovieWithMovieDetailsDto createMovieWithMovieDetailsDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                throw new NotImplementedException();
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

        public async Task<MovieDto> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                throw new NotImplementedException();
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
                throw new NotImplementedException();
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

        public async Task<IEnumerable<MovieDto>> ReadAllAsync(CancellationToken cancellationToken)
        {
            try
            {
                throw new NotImplementedException();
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

        public Task<IEnumerable<MovieDto>> ReadByActorNameAsync(CancellationToken cancellationToken)
        {
            try
            {
                throw new NotImplementedException();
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

        public Task<IEnumerable<MovieDto>> ReadByGenreNameAsync(CancellationToken cancellationToken)
        {
            try
            {
                throw new NotImplementedException();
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

        public async Task<MovieDto> ReadByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                throw new NotImplementedException();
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

        public Task<IEnumerable<MovieDto>> ReadByReviewerNameAsync(CancellationToken cancellationToken)
        {
            try
            {
                throw new NotImplementedException();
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

        public async Task<MovieDto> UpdateAsync(UpdateMovieDto updateMovieDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                throw new NotImplementedException();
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

        public async Task<MovieDto> UpdateGenresAsync(UpdateMovieGenresDto updateMovieGenresDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                throw new NotImplementedException();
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

        public async Task<MovieDto> UpdateWithMovieDetailsAsync(UpdateMovieWithMovieDetailsDto updateMovieWithMovieDetailsDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                throw new NotImplementedException();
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
