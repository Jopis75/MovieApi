using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Genres;

namespace Movie.Application.Services.Interfaces
{
    public interface IGenreService
    {
        Task<GenreDto> CreateAsync(CreateGenreDto createGenreDto, CancellationToken cancellationToken);

        Task<GenreDto> CreateWithMovieAsync(CreateGenreWithMovieDto createGenreWithMovieDto, CancellationToken cancellationToken);

        Task<GenreDto> DeleteAsync(int id, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

        Task<IEnumerable<GenreDto>> ReadAllAsync(CancellationToken cancellationToken);

        Task<PaginationResponseDto<GenreDto>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<GenreDto> ReadByIdAsync(int id, CancellationToken cancellationToken);

        Task<PaginationResponseDto<GenreDto>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<GenreDto> UpdateAsync(UpdateGenreDto updateGenreDto, CancellationToken cancellationToken);
    }
}
