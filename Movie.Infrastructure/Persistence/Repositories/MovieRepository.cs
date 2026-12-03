using Movie.Application.Interfaces.Persistence;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class MovieRepository(MovieDbContext movieDbContext) : RepositoryBase<Movie.Domain.Entities.Movie>(movieDbContext), IMovieRepository
    {
    }
}
