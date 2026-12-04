using Movie.Application.Dtos.MovieGenres;

namespace Movie.Application.Services.Interfaces
{
    public interface IMovieGenreService
    {
        Task<IEnumerable<MovieGenreDto>> ReadByGenreIdAsync(int genreId, CancellationToken cancellationToken);

        Task<IEnumerable<MovieGenreDto>> ReadByMovieIdAsync(int movieId, CancellationToken cancellationToken);
    }
}
