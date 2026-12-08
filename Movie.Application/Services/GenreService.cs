using AutoMapper;
using Movie.Application.Dtos.Actors;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Genres;
using Movie.Application.Interfaces.Persistence;
using Movie.Application.Services.Interfaces;
using Movie.Domain.Entities;

namespace Movie.Application.Services
{
    public class GenreService(IUnitOfWork unitOfWork, IMapper mapper) : IGenreService
    {
        public async Task<GenreDto> CreateAsync(CreateGenreDto createGenreDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var genre = mapper.Map<Genre>(createGenreDto);
                var createdGenre = await unitOfWork.GenreRepository.CreateAsync(genre, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<GenreDto>(createdGenre);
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

        public async Task<GenreDto> CreateWithMovieAsync(CreateGenreWithMovieDto createGenreWithMovieDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var genre = mapper.Map<Genre>(createGenreWithMovieDto);
                var createdGenre = await unitOfWork.GenreRepository.CreateAsync(genre, cancellationToken);

                var movieGenre = mapper.Map<MovieGenre>(createGenreWithMovieDto);
                movieGenre.GenreId = createdGenre.Id;
                await unitOfWork.MovieGenreRepository.CreateAsync(movieGenre, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<GenreDto>(createdGenre);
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

        public async Task<GenreDto> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var movieGenres = await unitOfWork.MovieGenreRepository.ReadByGenreIdAsync(id, cancellationToken);

                foreach (var movieGenre in movieGenres)
                {
                    await unitOfWork.MovieGenreRepository.DeleteAsync(movieGenre, cancellationToken);
                }

                var genre = await unitOfWork.GenreRepository.ReadByIdAsync(id, cancellationToken);
                var deletedGenre = await unitOfWork.GenreRepository.DeleteAsync(genre, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<GenreDto>(deletedGenre);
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
                var exists = await unitOfWork.GenreRepository.ExistsAsync(id, cancellationToken);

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

        public async Task<IEnumerable<GenreDto>> ReadAllAsync(CancellationToken cancellationToken)
        {
            try
            {
                var genres = await unitOfWork.GenreRepository.ReadAllAsync(cancellationToken);

                return genres.Select(mapper.Map<GenreDto>);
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

        public async Task<PaginationResponseDto<GenreDto>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);

                var paginationResponseDto = await unitOfWork.GenreRepository.ReadAllAsync(pageIndex, pageSize, cancellationToken);
                var genreDtos = paginationResponseDto.Items.Select(mapper.Map<GenreDto>);

                return new PaginationResponseDto<GenreDto>(genreDtos, paginationResponseDto.PageIndex, paginationResponseDto.PageSize, paginationResponseDto.TotalCount);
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

        public async Task<GenreDto> ReadByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var genre = await unitOfWork.GenreRepository.ReadByIdAsync(id, cancellationToken);

                return mapper.Map<GenreDto>(genre);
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

        public async Task<PaginationResponseDto<GenreDto>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);

                var paginationResponseDto = await unitOfWork.GenreRepository.ReadByMovieIdAsync(movieId, pageIndex, pageSize, cancellationToken);
                var genreDtos = paginationResponseDto.Items.Select(mapper.Map<GenreDto>);

                return new PaginationResponseDto<GenreDto>(genreDtos, paginationResponseDto.PageIndex, paginationResponseDto.PageSize, paginationResponseDto.TotalCount);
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

        public async Task<GenreDto> UpdateAsync(UpdateGenreDto updateGenreDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var genre = mapper.Map<Genre>(updateGenreDto);
                var updatedGenre = await unitOfWork.GenreRepository.UpdateAsync(genre, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<GenreDto>(updatedGenre);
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

        Task<PaginationResponseDto<GenreDto>> IGenreService.ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        Task<PaginationResponseDto<GenreDto>> IGenreService.ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
