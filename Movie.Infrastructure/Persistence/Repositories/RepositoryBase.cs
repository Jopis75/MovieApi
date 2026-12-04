using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Movie.Application.Interfaces.Persistence;
using Movie.Domain.Entities;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class RepositoryBase<TEntity>(MovieDbContext movieDbContext) : IRepositoryBase<TEntity>
        where TEntity : EntityBase, new()
    {
        public TEntity NullObject => new();

        public async Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken)
        {
            EntityEntry<TEntity> entityEntry = await movieDbContext.AddAsync<TEntity>(entity, cancellationToken);
            await movieDbContext.SaveChangesAsync(cancellationToken);

            return entityEntry.Entity;
        }

        public async Task<TEntity> DeleteAsync(TEntity entity, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            EntityEntry<TEntity> entityEntry = movieDbContext.Remove<TEntity>(entity);
            await movieDbContext.SaveChangesAsync(cancellationToken);

            return entityEntry.Entity;
        }

        public async Task<TEntity> DeleteByIdAsync(int id, CancellationToken cancellationToken)
        {
            var entity = await movieDbContext
                .Set<TEntity>()
                .Where(entity => entity.Id == id)
                .SingleAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            var entityEntry = movieDbContext.Remove<TEntity>(entity);
            await movieDbContext.SaveChangesAsync(cancellationToken);

            return entityEntry.Entity;
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
        {
            return await movieDbContext
                .Set<TEntity>()
                .AsNoTracking()
                .AnyAsync(entity => entity.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<TEntity>> ReadAllAsync(CancellationToken cancellationToken)
        {
            var entities = await movieDbContext
                .Set<TEntity>()
                .AsNoTracking()
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<TEntity> ReadByIdAsync(int id, CancellationToken cancellationToken)
        {
            var entity = await movieDbContext
                .Set<TEntity>()
                .AsNoTracking()
                .Where(entity => entity.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            if (entity == null)
            {
                return NullObject;
            }

            return entity;
        }

        public async Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            EntityEntry<TEntity> entityEntry = movieDbContext.Update<TEntity>(entity);
            await movieDbContext.SaveChangesAsync(cancellationToken);

            return entityEntry.Entity;
        }
    }
}
