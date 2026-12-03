using Movie.Application.Interfaces.Persistence;
using Movie.Domain.Entities;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class ActorRepository(MovieDbContext movieDbContext) : RepositoryBase<Actor>(movieDbContext), IActorRepository
    {
    }
}
