using Movie.Application.Dtos.Common;
using Movie.Domain.Entities;

namespace Movie.Application.Interfaces.Persistence
{
    public interface IMovieDetailsRepository : IRepositoryBase<MovieDetails>
    {
        Task<PaginationResponseDto<MovieDetails>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<PaginationResponseDto<MovieDetails>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken);
    }
}
