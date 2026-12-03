using Movie.Domain.Entities;

namespace Movie.Application.Interfaces.Persistence
{
    public interface IMovieActorRepository : IRepositoryBase<MovieActor>
    {
        Task<IEnumerable<MovieActor>> ReadByActorIdAsync(int actorId, CancellationToken cancellationToken);
    }
}
