using AutoMapper;
using Movie.Application.Dtos.MovieGenres;
using Movie.Application.Interfaces.Persistence;
using Movie.Application.Services.Interfaces;

namespace Movie.Application.Services
{
    public class MovieGenreService(IUnitOfWork unitOfWork, IMapper mapper) : IMovieGenreService
    {
        public async Task<IEnumerable<MovieGenreDto>> ReadByGenreIdAsync(int genreId, CancellationToken cancellationToken)
        {
            try
            {
                var movieGenres = await unitOfWork.MovieGenreRepository.ReadByGenreIdAsync(genreId, cancellationToken);

                return movieGenres.Select(mapper.Map<MovieGenreDto>);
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

        public async Task<IEnumerable<MovieGenreDto>> ReadByMovieIdAsync(int movieId, CancellationToken cancellationToken)
        {
            try
            {
                var movieGenres = await unitOfWork.MovieGenreRepository.ReadByMovieIdAsync(movieId, cancellationToken);

                return movieGenres.Select(mapper.Map<MovieGenreDto>);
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
    }
}
