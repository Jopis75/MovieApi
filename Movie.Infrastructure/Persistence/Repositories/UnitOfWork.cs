using Microsoft.EntityFrameworkCore.Storage;
using Movie.Application.Interfaces.Persistence;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork(
        MovieDbContext movieDbContext,
        IActorRepository actorRepository,
        IGenreRepository genreRepository,
        IMovieActorRepository movieActorRepository,
        IMovieGenreRepository movieGenreRepository,
        IMovieDetailsRepository movieDetailsRepository,
        IMovieRepository movieRepository,
        IReviewRepository reviewRepository) : IUnitOfWork
    {
        private IDbContextTransaction _dbContextTransaction = default!;

        public IActorRepository ActorRepository => actorRepository;

        public IGenreRepository GenreRepository => genreRepository;

        public IMovieActorRepository MovieActorRepository => movieActorRepository;

        public IMovieDetailsRepository MovieDetailsRepository => movieDetailsRepository;

        public IMovieGenreRepository MovieGenreRepository => movieGenreRepository;

        public IMovieRepository MovieRepository => movieRepository;

        public IReviewRepository ReviewRepository => reviewRepository;

        public async Task BeginTransactionAsync(CancellationToken cancellationToken)
        {
            _dbContextTransaction = await movieDbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken)
        {
            try
            {
                await movieDbContext.SaveChangesAsync(cancellationToken);
                await _dbContextTransaction.CommitAsync(cancellationToken);
            }
            catch (Exception)
            {
                await _dbContextTransaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        public void Dispose()
        {
            movieDbContext.Dispose();
            GC.SuppressFinalize(this);
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken)
        {
            await _dbContextTransaction.RollbackAsync(cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await movieDbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
