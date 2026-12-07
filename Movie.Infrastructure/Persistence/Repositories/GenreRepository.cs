using Microsoft.EntityFrameworkCore;
using Movie.Application.Interfaces.Persistence;
using Movie.Domain.Entities;
using Movie.Infrastructure.Persistence.DbContexts;

namespace Movie.Infrastructure.Persistence.Repositories
{
    public class GenreRepository(MovieDbContext movieDbContext) : RepositoryBase<Genre>(movieDbContext), IGenreRepository
    {
        public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
        {
            var exists = await movieDbContext
                .Set<Genre>()
                .AsNoTracking()
                .AnyAsync(genre => EF.Functions.Like(genre.Name, $"{name}"), cancellationToken);

            return exists;
        }
    }
}
