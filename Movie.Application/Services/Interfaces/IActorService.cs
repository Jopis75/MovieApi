using Movie.Application.Dtos.Actors;
using Movie.Application.Dtos.Common;

namespace Movie.Application.Services.Interfaces
{
    public interface IActorService
    {
        Task<ActorDto> CreateAsync(CreateActorDto createActorDto, CancellationToken cancellationToken);

        Task<ActorDto> CreateWithMovieAsync(CreateActorWithMovieDto createActorWithMovieDto, CancellationToken cancellationToken);

        Task<ActorDto> DeleteAsync(int id, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

        Task<IEnumerable<ActorDto>> ReadAllAsync(CancellationToken cancellationToken);

        Task<PaginationResponseDto<ActorDto>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<ActorDto> ReadByIdAsync(int id, CancellationToken cancellationToken);

        Task<PaginationResponseDto<ActorDto>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<ActorDto> UpdateAsync(UpdateActorDto updateActorDto, CancellationToken cancellationToken);
    }
}
