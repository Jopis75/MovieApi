using Movie.Application.Dtos.Common;
using Movie.Domain.Entities;

namespace Movie.Application.Interfaces.Persistence
{
    public interface IActorRepository : IRepositoryBase<Actor>
    {
        Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken);

        Task<PaginatedResultDto<Actor>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<PaginatedResultDto<Actor>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken);
    }
}
