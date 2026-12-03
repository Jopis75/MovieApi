using Movie.Domain.Entities;

namespace Movie.Application.Interfaces.Persistence
{
    public interface IMovieGenreRepository : IRepositoryBase<MovieGenre>
    {
        Task<IEnumerable<MovieGenre>> ReadByGenreIdAsync(int genreId, CancellationToken cancellationToken);

        Task<IEnumerable<MovieGenre>> ReadByMovieIdAsync(int movieId, CancellationToken cancellationToken);
    }
}
