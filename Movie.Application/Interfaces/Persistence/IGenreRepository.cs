using Movie.Domain.Entities;

namespace Movie.Application.Interfaces.Persistence
{
    public interface IGenreRepository : IRepositoryBase<Genre>
    {
        Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken);
    }
}
