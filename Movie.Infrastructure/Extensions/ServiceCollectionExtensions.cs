using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Movie.Application.Interfaces.Identity;
using Movie.Application.Interfaces.Persistence;
using Movie.Application.Models;
using Movie.Domain.Entities;
using Movie.Infrastructure.Identity.Services;
using Movie.Infrastructure.Persistence.DbContexts;
using Movie.Infrastructure.Persistence.Repositories;
using System.Text;

namespace Movie.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection serviceCollection, IConfiguration configuration)
        {
            serviceCollection.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
            serviceCollection.AddDbContexts(configuration);
            serviceCollection.AddRepositories();
            serviceCollection.AddUnitOfWork();
            serviceCollection.AddServices();
            serviceCollection.AddAuthentication(configuration);
            serviceCollection.AddIdentity();
            return serviceCollection;
        }

        private static IServiceCollection AddAuthentication(this IServiceCollection serviceCollection, IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("JwtSettings");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

            serviceCollection
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings["Issuer"],
                        ValidAudience = jwtSettings["Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(key)
                    };
                });
            return serviceCollection;
        }

        private static IServiceCollection AddDbContexts(this IServiceCollection serviceCollection, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MovieDbContext") ?? throw new InvalidOperationException("Connection string 'MovieDbContext' not found.");
            serviceCollection.AddDbContext<MovieDbContext>(options => options.UseSqlServer(connectionString));
            return serviceCollection;
        }

        private static IServiceCollection AddIdentity(this IServiceCollection serviceCollection)
        {
            serviceCollection
                .AddIdentityCore<ApplicationUser>(options =>
                {
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequiredLength = 8;
                })
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<MovieDbContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();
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

        private static IServiceCollection AddServices(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IApplicationUserService, ApplicationUserService>();
            serviceCollection.AddScoped<IAuthenticationService, AuthenticationService>();
            serviceCollection.AddScoped<IJwtSecurityService, JwtSecurityService>();
            return serviceCollection;
        }

        private static IServiceCollection AddUnitOfWork(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IUnitOfWork, UnitOfWork>();
            return serviceCollection;
        }
    }
}
