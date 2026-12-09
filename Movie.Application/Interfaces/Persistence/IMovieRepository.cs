using Movie.Application.Dtos.Common;

namespace Movie.Application.Interfaces.Persistence
{
    public interface IMovieRepository : IRepositoryBase<Movie.Domain.Entities.Movie>
    {
        Task<bool> ExistsByTitleAsync(string title, CancellationToken cancellationToken);

        Task<bool> ExistsByTitleAsync(int id, string title, CancellationToken cancellationToken);

        Task<PaginationResponseDto<Movie.Domain.Entities.Movie>> ReadAllDetailAsync(int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<PaginationResponseDto<Movie.Domain.Entities.Movie>> ReadByActorNameAndGenreNameDetailAsync(string actorName, string genreName, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<PaginationResponseDto<Movie.Domain.Entities.Movie>> ReadByActorNameDetailAsync(string actorName, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<PaginationResponseDto<Movie.Domain.Entities.Movie>> ReadByGenreNameDetailAsync(string genreName, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<Movie.Domain.Entities.Movie> ReadByIdDetailAsync(int id, CancellationToken cancellationToken);

        Task<PaginationResponseDto<Movie.Domain.Entities.Movie>> ReadByReviewerNameDetailAsync(string reviewerName, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<PaginationResponseDto<Movie.Domain.Entities.Movie>> ReadByYearInclusiveBetweenAsync(int fromYear, int toYear, int pageIndex, int pageSize, CancellationToken cancellationToken);
    }
}
