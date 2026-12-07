using Movie.Domain.Entities;

namespace Movie.Application.Interfaces.Persistence
{
    public interface IActorRepository : IRepositoryBase<Actor>
    {
        Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken);
    }
}
