using AutoMapper;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.MovieGenres;
using Movie.Application.Dtos.Movies;
using Movie.Application.Interfaces.Persistence;
using Movie.Application.Services.Interfaces;
using Movie.Domain.Entities;

namespace Movie.Application.Services
{
    public class MovieService(IUnitOfWork unitOfWork, IMapper mapper) : IMovieService
    {
        public async Task<MovieDto> CreateWithMovieDetailsAsync(CreateMovieWithMovieDetailsDto createMovieWithMovieDetailsDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var movieDetails = mapper.Map<MovieDetails>(createMovieWithMovieDetailsDto);
                var createdMovieDetails = await unitOfWork.MovieDetailsRepository.CreateAsync(movieDetails, cancellationToken);

                var movie = mapper.Map<Movie.Domain.Entities.Movie>(createMovieWithMovieDetailsDto);
                movie.MovieDetailsId = createdMovieDetails.Id;
                var createdMovie = await unitOfWork.MovieRepository.CreateAsync(movie, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<MovieDto>(createdMovie);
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

        public async Task<MovieDto> CreateWithMovieDetailsAndGenresAsync(CreateMovieWithMovieDetailsAndGenresDto createMovieWithMovieDetailsAndGenresDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var movieDetails = mapper.Map<MovieDetails>(createMovieWithMovieDetailsAndGenresDto);
                var createdMovieDetails = await unitOfWork.MovieDetailsRepository.CreateAsync(movieDetails, cancellationToken);

                var movie = mapper.Map<Movie.Domain.Entities.Movie>(createMovieWithMovieDetailsAndGenresDto);
                movie.MovieDetailsId = createdMovieDetails.Id;
                var createdMovie = await unitOfWork.MovieRepository.CreateAsync(movie, cancellationToken);

                var movieGenres = createMovieWithMovieDetailsAndGenresDto
                    .GenreIds
                    .Select(genreId => new MovieGenre { MovieId = createdMovie.Id, GenreId = genreId })
                    .ToList();

                foreach (var movieGenre in movieGenres)
                {
                    await unitOfWork.MovieGenreRepository.CreateAsync(movieGenre, cancellationToken);
                }

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<MovieDto>(createdMovie);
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

                var movie = await unitOfWork.MovieRepository.ReadByIdDetailAsync(id, cancellationToken);

                // Delete the associated MovieDetails.
                await unitOfWork.MovieDetailsRepository.DeleteAsync(movie.MovieDetails, cancellationToken);

                // Delete the associated Reviews.
                for (var i = 0; i < movie.Reviews.Count; i++)
                {
                    await unitOfWork.ReviewRepository.DeleteAsync(movie.Reviews.ElementAt(i), cancellationToken);
                }

                // Delete the associated MovieGenres.
                for (var i = 0; i < movie.MovieGenres.Count; i++)
                {
                    await unitOfWork.MovieGenreRepository.DeleteAsync(movie.MovieGenres.ElementAt(i), cancellationToken);
                }

                // Delete the associated MovieActors.
                for (var i = 0; i < movie.MovieActors.Count; i++)
                {
                    await unitOfWork.MovieActorRepository.DeleteAsync(movie.MovieActors.ElementAt(i), cancellationToken);
                }

                // Delete the Movie.
                var deletedMovie = await unitOfWork.MovieRepository.DeleteAsync(movie, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<MovieDto>(deletedMovie);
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
                var exists = await unitOfWork.MovieRepository.ExistsAsync(id, cancellationToken);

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

        public async Task<IEnumerable<MovieDto>> ReadAllAsync(CancellationToken cancellationToken)
        {
            try
            {
                var movies = await unitOfWork.MovieRepository.ReadAllAsync(cancellationToken);

                return movies.Select(mapper.Map<MovieDto>);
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

        public async Task<PaginationResponseDto<MovieDetailDto>> ReadAllDetailAsync(int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);

                var paginationResponseDto = await unitOfWork.MovieRepository.ReadAllDetailAsync(pageIndex, pageSize, cancellationToken);
                var movieDetailDtos = paginationResponseDto.Items.Select(mapper.Map<MovieDetailDto>);

                return new PaginationResponseDto<MovieDetailDto>(movieDetailDtos, paginationResponseDto.PageIndex, paginationResponseDto.PageSize, paginationResponseDto.TotalCount);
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

        public async Task<PaginationResponseDto<MovieDetailDto>> ReadByActorNameAndGenreNameDetailAsync(string actorName, string genreName, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);

                var paginationResponseDto = await unitOfWork.MovieRepository.ReadByActorNameAndGenreNameDetailAsync(actorName, genreName, pageIndex, pageSize, cancellationToken);
                var movieDetailDtos = paginationResponseDto.Items.Select(mapper.Map<MovieDetailDto>);

                return new PaginationResponseDto<MovieDetailDto>(movieDetailDtos, paginationResponseDto.PageIndex, paginationResponseDto.PageSize, paginationResponseDto.TotalCount);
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

        public async Task<PaginationResponseDto<MovieDetailDto>> ReadByActorNameDetailAsync(string actorName, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);

                var paginationResponseDto = await unitOfWork.MovieRepository.ReadByActorNameDetailAsync(actorName, pageIndex, pageSize, cancellationToken);
                var movieDetailDtos = paginationResponseDto.Items.Select(mapper.Map<MovieDetailDto>);

                return new PaginationResponseDto<MovieDetailDto>(movieDetailDtos, paginationResponseDto.PageIndex, paginationResponseDto.PageSize, paginationResponseDto.TotalCount);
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

        public async Task<PaginationResponseDto<MovieDetailDto>> ReadByGenreNameDetailAsync(string genreName, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);

                var paginationResponseDto = await unitOfWork.MovieRepository.ReadByGenreNameDetailAsync(genreName, pageIndex, pageSize, cancellationToken);
                var movieDetailDtos = paginationResponseDto.Items.Select(mapper.Map<MovieDetailDto>);

                return new PaginationResponseDto<MovieDetailDto>(movieDetailDtos, paginationResponseDto.PageIndex, paginationResponseDto.PageSize, paginationResponseDto.TotalCount);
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
                var movie = await unitOfWork.MovieRepository.ReadByIdAsync(id, cancellationToken);

                return mapper.Map<MovieDto>(movie);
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

        public async Task<MovieDetailDto> ReadByIdDetailAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var movie = await unitOfWork.MovieRepository.ReadByIdDetailAsync(id, cancellationToken);

                return mapper.Map<MovieDetailDto>(movie);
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

        public async Task<PaginationResponseDto<MovieDetailDto>> ReadByReviewerNameDetailAsync(string reviewerName, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);

                var paginationResponseDto = await unitOfWork.MovieRepository.ReadByReviewerNameDetailAsync(reviewerName, pageIndex, pageSize, cancellationToken);
                var movieDetailDtos = paginationResponseDto.Items.Select(mapper.Map<MovieDetailDto>);

                return new PaginationResponseDto<MovieDetailDto>(movieDetailDtos, paginationResponseDto.PageIndex, paginationResponseDto.PageSize, paginationResponseDto.TotalCount);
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

        public async Task<PaginationResponseDto<MovieDetailDto>> ReadByYearInclusiveBetweenAsync(int fromYear, int toYear, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);

                var paginationResponseDto = await unitOfWork.MovieRepository.ReadByYearInclusiveBetweenAsync(fromYear, toYear, pageIndex, pageSize, cancellationToken);
                var movieDetailDtos = paginationResponseDto.Items.Select(mapper.Map<MovieDetailDto>);

                return new PaginationResponseDto<MovieDetailDto>(movieDetailDtos, paginationResponseDto.PageIndex, paginationResponseDto.PageSize, paginationResponseDto.TotalCount);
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

                var movie = mapper.Map<Movie.Domain.Entities.Movie>(updateMovieDto);
                var updatedMovie = await unitOfWork.MovieRepository.UpdateAsync(movie, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<MovieDto>(updatedMovie);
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

        public async Task<IEnumerable<MovieGenreDto>> UpdateGenresAsync(UpdateMovieGenresDto updateMovieGenresDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var oldMovieGenres = await unitOfWork.MovieGenreRepository.ReadByMovieIdAsync(updateMovieGenresDto.Id, cancellationToken);

                foreach (var oldMovieGenre in oldMovieGenres)
                {
                    await unitOfWork.MovieGenreRepository.DeleteAsync(oldMovieGenre, cancellationToken);
                }

                var newMovieGenres = updateMovieGenresDto
                    .GenreIds
                    .Select(genreId => new MovieGenre { MovieId = updateMovieGenresDto.Id, GenreId = genreId })
                    .ToList();

                foreach (var newMovieGenre in newMovieGenres)
                {
                    await unitOfWork.MovieGenreRepository.CreateAsync(newMovieGenre, cancellationToken);
                }

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return newMovieGenres.Select(mapper.Map<MovieGenreDto>);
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

                var movie = mapper.Map<Movie.Domain.Entities.Movie>(updateMovieWithMovieDetailsDto);
                var updatedMovie = await unitOfWork.MovieRepository.UpdateAsync(movie, cancellationToken);

                var movieDetails = mapper.Map<MovieDetails>(updateMovieWithMovieDetailsDto);
                await unitOfWork.MovieDetailsRepository.UpdateAsync(movieDetails, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<MovieDto>(updatedMovie);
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

        public async Task<MovieDto> UpdateDurationAsync(UpdateMovieDurationDto updateMovieDurationDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var movie = await unitOfWork.MovieRepository.ReadByIdAsync(updateMovieDurationDto.Id, cancellationToken);
                movie.Duration = updateMovieDurationDto.Duration;
                var updatedMovie = await unitOfWork.MovieRepository.UpdateAsync(movie, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<MovieDto>(updatedMovie);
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

        public async Task<MovieDto> UpdateYearAsync(UpdateMovieYearDto updateMovieYearDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var movie = await unitOfWork.MovieRepository.ReadByIdAsync(updateMovieYearDto.Id, cancellationToken);
                movie.Year = updateMovieYearDto.Year;
                var updatedMovie = await unitOfWork.MovieRepository.UpdateAsync(movie, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<MovieDto>(updatedMovie);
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
