using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.MovieGenres;
using Movie.Application.Dtos.Movies;

namespace Movie.Application.Services.Interfaces
{
    public interface IMovieService
    {
        Task<MovieDto> CreateWithMovieDetailsAsync(CreateMovieWithMovieDetailsDto createMovieWithMovieDetailsDto, CancellationToken cancellationToken);

        Task<MovieDto> CreateWithMovieDetailsAndGenresAsync(CreateMovieWithMovieDetailsAndGenresDto createMovieWithMovieDetailsAndGenresDto, CancellationToken cancellationToken);

        Task<MovieDto> DeleteAsync(int id, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

        Task<IEnumerable<MovieDto>> ReadAllAsync(CancellationToken cancellationToken);

        Task<PaginationResponseDto<MovieDetailDto>> ReadAllDetailAsync(int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<PaginationResponseDto<MovieDetailDto>> ReadByActorNameAndGenreNameDetailAsync(string actorName, string genreName, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<PaginationResponseDto<MovieDetailDto>> ReadByActorNameDetailAsync(string actorName, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<PaginationResponseDto<MovieDetailDto>> ReadByGenreNameDetailAsync(string genreName, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<MovieDto> ReadByIdAsync(int id, CancellationToken cancellationToken);

        Task<MovieDetailDto> ReadByIdDetailAsync(int id, CancellationToken cancellationToken);

        Task<PaginationResponseDto<MovieDetailDto>> ReadByReviewerNameDetailAsync(string reviewerName, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<PaginationResponseDto<MovieDetailDto>> ReadByYearInclusiveBetweenAsync(int fromYear, int toYear, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<MovieDto> UpdateAsync(UpdateMovieDto updateMovieDto, CancellationToken cancellationToken);

        Task<MovieDto> UpdateDurationAsync(UpdateMovieDurationDto updateMovieDurationDto, CancellationToken cancellationToken);

        Task<IEnumerable<MovieGenreDto>> UpdateGenresAsync(UpdateMovieGenresDto updateMovieGenresDto, CancellationToken cancellationToken);

        Task<MovieDto> UpdateWithMovieDetailsAsync(UpdateMovieWithMovieDetailsDto updateMovieWithMovieDetailsDto, CancellationToken cancellationToken);

        Task<MovieDto> UpdateYearAsync(UpdateMovieYearDto updateMovieYearDto, CancellationToken cancellationToken);
    }
}
