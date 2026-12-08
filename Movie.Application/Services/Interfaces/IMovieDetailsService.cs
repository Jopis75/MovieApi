using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.MovieDetails;

namespace Movie.Application.Services.Interfaces
{
    public interface IMovieDetailsService
    {
        Task<MovieDetailsDto> DeleteAsync(int id, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

        Task<IEnumerable<MovieDetailsDto>> ReadAllAsync(CancellationToken cancellationToken);

        Task<PaginatedResultDto<MovieDetailsDto>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<MovieDetailsDto> ReadByIdAsync(int id, CancellationToken cancellationToken);

        Task<PaginatedResultDto<MovieDetailsDto>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<MovieDetailsDto> UpdateAsync(UpdateMovieDetailsDto updateMovieDetailsDto, CancellationToken cancellationToken);
    }
}
