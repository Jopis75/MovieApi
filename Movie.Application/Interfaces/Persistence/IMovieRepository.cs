namespace Movie.Application.Interfaces.Persistence
{
    public interface IMovieRepository : IRepositoryBase<Movie.Domain.Entities.Movie>
    {
        Task<IEnumerable<Movie.Domain.Entities.Movie>> ReadByActorNameAndGenreNameAsync(string actorName, string genreName, CancellationToken cancellationToken);

        Task<IEnumerable<Movie.Domain.Entities.Movie>> ReadByActorNameAsync(string actorName, CancellationToken cancellationToken);

        Task<IEnumerable<Movie.Domain.Entities.Movie>> ReadByGenreNameAsync(string genreName, CancellationToken cancellationToken);

        Task<IEnumerable<Movie.Domain.Entities.Movie>> ReadByReviewerNameAsync(string reviewerName, CancellationToken cancellationToken);
    }
}
