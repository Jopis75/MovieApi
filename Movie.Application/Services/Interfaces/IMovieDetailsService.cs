using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.MovieDetails;

namespace Movie.Application.Services.Interfaces
{
    public interface IMovieDetailsService
    {
        Task<MovieDetailsDto> DeleteAsync(int id, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

        Task<IEnumerable<MovieDetailsDto>> ReadAllAsync(CancellationToken cancellationToken);

        Task<PaginationResponseDto<MovieDetailsDto>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<MovieDetailsDto> ReadByIdAsync(int id, CancellationToken cancellationToken);

        Task<PaginationResponseDto<MovieDetailsDto>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<MovieDetailsDto> UpdateAsync(UpdateMovieDetailsDto updateMovieDetailsDto, CancellationToken cancellationToken);

        Task<MovieDetailsDto> UpdateBudgetAsync(UpdateMovieDetailsBudgetDto updateMovieDetailsBudgetDto, CancellationToken cancellationToken);

        Task<MovieDetailsDto> UpdateSynopsisAsync(UpdateMovieDetailsSynopsisDto updateMovieDetailsSynopsisDto, CancellationToken cancellationToken);
    }
}
