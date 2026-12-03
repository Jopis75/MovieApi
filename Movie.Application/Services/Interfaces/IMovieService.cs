using Movie.Application.Dtos.Movies;

namespace Movie.Application.Services.Interfaces
{
    public interface IMovieService
    {
        Task<MovieDto> CreateAsync(CreateMovieDto createMovieDto, CancellationToken cancellationToken);

        Task<MovieDto> CreateWithMovieDetailsAsync(CreateMovieWithMovieDetailsDto createMovieWithMovieDetailsDto, CancellationToken cancellationToken);

        Task<MovieDto> DeleteAsync(int id, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

        Task<IEnumerable<MovieDto>> ReadAllAsync(CancellationToken cancellationToken);

        Task<IEnumerable<MovieDto>> ReadByActorNameAsync(CancellationToken cancellationToken);

        Task<IEnumerable<MovieDto>> ReadByGenreNameAsync(CancellationToken cancellationToken);

        Task<MovieDto> ReadByIdAsync(int id, CancellationToken cancellationToken);

        Task<IEnumerable<MovieDto>> ReadByReviewerNameAsync(CancellationToken cancellationToken);

        Task<MovieDto> UpdateAsync(UpdateMovieDto updateMovieDto, CancellationToken cancellationToken);

        Task<MovieDto> UpdateGenresAsync(UpdateMovieGenresDto updateMovieGenresDto, CancellationToken cancellationToken);

        Task<MovieDto> UpdateWithMovieDetailsAsync(UpdateMovieWithMovieDetailsDto updateMovieWithMovieDetailsDto, CancellationToken cancellationToken);
    }
}
