using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Movie.Application.Interfaces.Persistence;
using Movie.Infrastructure.Persistence.DbContexts;
using Movie.Infrastructure.Persistence.Repositories;

namespace Movie.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection serviceCollection, IConfiguration configuration)
        {
            serviceCollection.AddDbContexts(configuration);
            serviceCollection.AddRepositories();
            serviceCollection.AddUnitOfWork();
            return serviceCollection;
        }

        private static IServiceCollection AddDbContexts(this IServiceCollection serviceCollection, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MovieDbContext") ?? throw new InvalidOperationException("Connection string 'MovieDbContext' not found.");
            serviceCollection.AddDbContext<MovieDbContext>(options => options.UseSqlServer(connectionString));
            return serviceCollection;
        }

        private static IServiceCollection AddRepositories(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IActorRepository, ActorRepository>();
            serviceCollection.AddScoped<IGenreRepository, GenreRepository>();
            serviceCollection.AddScoped<IMovieActorRepository, MovieActorRepository>();
            serviceCollection.AddScoped<IMovieDetailsRepository, MovieDetailsRepository>();
            serviceCollection.AddScoped<IMovieGenreRepository, MovieGenreRepository>();
            serviceCollection.AddScoped<IMovieRepository, MovieRepository>();
            serviceCollection.AddScoped<IReviewRepository, ReviewRepository>();
            return serviceCollection;
        }

        private static IServiceCollection AddUnitOfWork(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IUnitOfWork, UnitOfWork>();
            return serviceCollection;
        }
    }
}
