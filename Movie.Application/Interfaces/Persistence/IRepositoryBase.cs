using Movie.Domain.Entities;

namespace Movie.Application.Interfaces.Persistence
{
    public interface IRepositoryBase<TEntity>
        where TEntity : EntityBase, new()
    {
        TEntity NullObject { get; }

        Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken);

        Task<TEntity> DeleteAsync(TEntity entity, CancellationToken cancellationToken);

        Task<TEntity> DeleteByIdAsync(int id, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

        Task<IEnumerable<TEntity>> ReadAllAsync(CancellationToken cancellationToken);

        Task<TEntity> ReadByIdAsync(int id, CancellationToken cancellationToken);

        Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellationToken);
    }
}
