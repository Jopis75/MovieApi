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

        Task<IEnumerable<MovieDetailDto>> ReadAllDetailAsync(CancellationToken cancellationToken);

        Task<IEnumerable<MovieDto>> ReadByActorNameAndGenreNameAsync(string actorName, string genreName, CancellationToken cancellationToken);

        Task<IEnumerable<MovieDto>> ReadByActorNameAsync(string actorName, CancellationToken cancellationToken);

        Task<IEnumerable<MovieDto>> ReadByGenreNameAsync(string genreName, CancellationToken cancellationToken);

        Task<MovieDto> ReadByIdAsync(int id, CancellationToken cancellationToken);

        Task<MovieDetailDto> ReadByIdDetailAsync(int id, CancellationToken cancellationToken);

        Task<IEnumerable<MovieDto>> ReadByReviewerNameAsync(string reviewerName, CancellationToken cancellationToken);

        Task<MovieDto> UpdateAsync(UpdateMovieDto updateMovieDto, CancellationToken cancellationToken);

        Task<IEnumerable<MovieGenreDto>> UpdateGenresAsync(UpdateMovieGenresDto updateMovieGenresDto, CancellationToken cancellationToken);

        Task<MovieDto> UpdateWithMovieDetailsAsync(UpdateMovieWithMovieDetailsDto updateMovieWithMovieDetailsDto, CancellationToken cancellationToken);
    }
}
