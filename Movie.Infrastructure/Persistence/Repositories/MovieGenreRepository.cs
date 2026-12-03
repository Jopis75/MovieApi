using Movie.Application.Interfaces.Persistence;
using Movie.Domain.Entities;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class MovieGenreRepository(MovieDbContext movieDbContext) : RepositoryBase<MovieGenre>(movieDbContext), IMovieGenreRepository
    {
    }
}
