using Microsoft.EntityFrameworkCore;
using Movie.Application.Interfaces.Persistence;
using Movie.Domain.Entities;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class ActorRepository(MovieDbContext movieDbContext) : RepositoryBase<Actor>(movieDbContext), IActorRepository
    {
        public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
        {
            return await movieDbContext
                .Set<Actor>()
                .AsNoTracking()
                .AnyAsync(actor => EF.Functions.Like(actor.Name, $"{name}"), cancellationToken);
        }
    }
}
