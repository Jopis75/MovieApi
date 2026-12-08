using Movie.Application.Dtos.Common;
using Movie.Domain.Entities;

namespace Movie.Application.Interfaces.Persistence
{
    public interface IGenreRepository : IRepositoryBase<Genre>
    {
        Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken);

        Task<PaginatedResultDto<Genre>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<PaginatedResultDto<Genre>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken);
    }
}
