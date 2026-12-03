namespace Movie.Application.Interfaces.Persistence
{
    public interface IUnitOfWork : IDisposable
    {
        IActorRepository ActorRepository { get; }

        IGenreRepository GenreRepository { get; }

        IMovieActorRepository MovieActorRepository { get; }

        IMovieDetailsRepository MovieDetailsRepository { get; }

        IMovieGenreRepository MovieGenreRepository { get; }

        IMovieRepository MovieRepository { get; }

        IReviewRepository ReviewRepository { get; }

        Task BeginTransactionAsync(CancellationToken cancellationToken);

        Task CommitTransactionAsync(CancellationToken cancellationToken);

        Task RollbackTransactionAsync(CancellationToken cancellationToken);

        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
