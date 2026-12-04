using AutoMapper;
using Movie.Application.Dtos.MovieGenres;
using Movie.Application.Dtos.Movies;
using Movie.Application.Interfaces.Persistence;
using Movie.Application.Services.Interfaces;
using Movie.Domain.Entities;

namespace Movie.Application.Services
{
    public class MovieService(IUnitOfWork unitOfWork, IMapper mapper) : IMovieService
    {
        //public async Task<MovieDto> CreateAsync(CreateMovieDto createMovieDto, CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        await unitOfWork.BeginTransactionAsync(cancellationToken);

        //        throw new NotImplementedException();
        //    }
        //    catch (OperationCanceledException)
        //    {
        //        // ToDo: Add specific logging.
        //        await unitOfWork.RollbackTransactionAsync(cancellationToken);
        //        throw;
        //    }
        //    catch (Exception)
        //    {
        //        // ToDo: Add specific logging.
        //        await unitOfWork.RollbackTransactionAsync(cancellationToken);
        //        throw;
        //    }
        //}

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

                var movie = await unitOfWork.MovieRepository.ReadByIdAsync(id, cancellationToken);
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

        public async Task<IEnumerable<MovieDetailDto>> ReadAllDetailAsync(CancellationToken cancellationToken)
        {
            try
            {
                var movies = await unitOfWork.MovieRepository.ReadAllDetailAsync(cancellationToken);

                return movies.Select(mapper.Map<MovieDetailDto>);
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

        public async Task<IEnumerable<MovieDto>> ReadByActorNameAndGenreNameAsync(string actorName, string genreName, CancellationToken cancellationToken)
        {
            try
            {
                var movies = await unitOfWork.MovieRepository.ReadByActorNameAndGenreNameAsync(actorName, genreName, cancellationToken);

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

        public async Task<IEnumerable<MovieDto>> ReadByActorNameAsync(string actorName, CancellationToken cancellationToken)
        {
            try
            {
                var movies = await unitOfWork.MovieRepository.ReadByActorNameAsync(actorName, cancellationToken);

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

        public async Task<IEnumerable<MovieDto>> ReadByGenreNameAsync(string genreName, CancellationToken cancellationToken)
        {
            try
            {
                var movies = await unitOfWork.MovieRepository.ReadByGenreNameAsync(genreName, cancellationToken);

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

        public async Task<IEnumerable<MovieDto>> ReadByReviewerNameAsync(string reviewerName, CancellationToken cancellationToken)
        {
            try
            {
                var movies = await unitOfWork.MovieRepository.ReadByReviewerNameAsync(reviewerName, cancellationToken);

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
