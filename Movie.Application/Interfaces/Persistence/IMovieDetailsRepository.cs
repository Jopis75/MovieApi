using Movie.Application.Dtos.Common;
using Movie.Domain.Entities;

namespace Movie.Application.Interfaces.Persistence
{
    public interface IMovieDetailsRepository : IRepositoryBase<MovieDetails>
    {
        Task<PaginatedResultDto<MovieDetails>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<PaginatedResultDto<MovieDetails>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken);
    }
}
