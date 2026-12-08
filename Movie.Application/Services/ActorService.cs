using AutoMapper;
using Movie.Application.Dtos.Actors;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Movies;
using Movie.Application.Interfaces.Persistence;
using Movie.Application.Services.Interfaces;
using Movie.Domain.Entities;

namespace Movie.Application.Services
{
    public class ActorService(IUnitOfWork unitOfWork, IMapper mapper) : IActorService
    {
        public async Task<ActorDto> CreateAsync(CreateActorDto createActorDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var actor = mapper.Map<Actor>(createActorDto);
                var createdActor = await unitOfWork.ActorRepository.CreateAsync(actor, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<ActorDto>(createdActor);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        public async Task<ActorDto> CreateWithMovieAsync(CreateActorWithMovieDto createActorWithMovieDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var actor = mapper.Map<Actor>(createActorWithMovieDto);
                var createdActor = await unitOfWork.ActorRepository.CreateAsync(actor, cancellationToken);

                var movieActor = mapper.Map<MovieActor>(createActorWithMovieDto);
                movieActor.ActorId = createdActor.Id;
                await unitOfWork.MovieActorRepository.CreateAsync(movieActor, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<ActorDto>(createdActor);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        public async Task<ActorDto> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var movieActors = await unitOfWork.MovieActorRepository.ReadByActorIdAsync(id, cancellationToken);

                foreach (var movieActor in movieActors)
                {
                    await unitOfWork.MovieActorRepository.DeleteAsync(movieActor, cancellationToken);
                }

                var actor = await unitOfWork.ActorRepository.ReadByIdAsync(id, cancellationToken);
                var deletedActor = await unitOfWork.ActorRepository.DeleteAsync(actor, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<ActorDto>(deletedActor);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var exists = await unitOfWork.ActorRepository.ExistsAsync(id, cancellationToken);

                return exists;
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                throw;
            }
        }

        public async Task<IEnumerable<ActorDto>> ReadAllAsync(CancellationToken cancellationToken)
        {
            try
            {
                var actors = await unitOfWork.ActorRepository.ReadAllAsync(cancellationToken);

                return actors.Select(mapper.Map<ActorDto>);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                throw;
            }
        }

        public async Task<PaginationResponseDto<ActorDto>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);

                var paginationResponseDto = await unitOfWork.ActorRepository.ReadAllAsync(pageIndex, pageSize, cancellationToken);
                var actorDtos = paginationResponseDto.Items.Select(mapper.Map<ActorDto>);

                return new PaginationResponseDto<ActorDto>(actorDtos, paginationResponseDto.PageIndex, paginationResponseDto.PageSize, paginationResponseDto.TotalCount);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                throw;
            }
        }

        public async Task<ActorDto> ReadByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var actor = await unitOfWork.ActorRepository.ReadByIdAsync(id, cancellationToken);

                return mapper.Map<ActorDto>(actor);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                throw;
            }
        }

        public async Task<PaginationResponseDto<ActorDto>> ReadByMovieIdAsync(int movieId, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            try
            {
                pageSize = Math.Min(pageSize, 100);

                var paginationResponseDto = await unitOfWork.ActorRepository.ReadByMovieIdAsync(movieId, pageIndex, pageSize, cancellationToken);
                var actorDtos = paginationResponseDto.Items.Select(mapper.Map<ActorDto>);

                return new PaginationResponseDto<ActorDto>(actorDtos, paginationResponseDto.PageIndex, paginationResponseDto.PageSize, paginationResponseDto.TotalCount);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                throw;
            }
        }

        public async Task<ActorDto> UpdateAsync(UpdateActorDto updateActorDto, CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);

                var actor = mapper.Map<Actor>(updateActorDto);
                var updatedActor = await unitOfWork.ActorRepository.UpdateAsync(actor, cancellationToken);

                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return mapper.Map<ActorDto>(updatedActor);
            }
            catch (OperationCanceledException)
            {
                // ToDo: Add specific logging.
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
            catch (Exception)
            {
                // ToDo: Add specific logging.
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }
    }
}
