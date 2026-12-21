using FluentValidation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Movie.Application.Dtos.Actors;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Genres;
using Movie.Application.Dtos.Identity;
using Movie.Application.Dtos.MovieDetails;
using Movie.Application.Dtos.Movies;
using Movie.Application.Dtos.Reviews;
using Movie.Application.Interfaces.Identity;
using Movie.Application.Profiles;
using Movie.Application.Services;
using Movie.Application.Services.Interfaces;
using Movie.Application.Validators.Actors;
using Movie.Application.Validators.Authentication;
using Movie.Application.Validators.Common;
using Movie.Application.Validators.Genres;
using Movie.Application.Validators.MovieDetails;
using Movie.Application.Validators.Movies;
using Movie.Application.Validators.Reviews;

namespace Movie.Application.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddAutoMapper();
            serviceCollection.AddValidators();
            serviceCollection.AddServices();
            return serviceCollection;
        }

        private static IServiceCollection AddAutoMapper(this IServiceCollection serviceCollection)
        {
            // services.AddAutoMapper(cfg => { }, typeof(ProfileTypeFromAssembly1), typeof(ProfileTypeFromAssembly2) /*, ...*/);
            serviceCollection.AddAutoMapper(cfg => { }, typeof(MovieProfile));
            return serviceCollection;
        }

        private static IServiceCollection AddServices(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IActorService, ActorService>();
            serviceCollection.AddScoped<IGenreService, GenreService>();
            serviceCollection.AddScoped<IMovieActorService, MovieActorService>();
            serviceCollection.AddScoped<IMovieDetailsService, MovieDetailsService>();
            serviceCollection.AddScoped<IMovieGenreService, MovieGenreService>();
            serviceCollection.AddScoped<IMovieService, MovieService>();
            serviceCollection.AddScoped<IReviewService, ReviewService>();
            return serviceCollection;
        }

        private static IServiceCollection AddValidators(this IServiceCollection serviceCollection)
        {
            // Actor.
            serviceCollection.AddScoped<IValidator<CreateActorDto>, CreateActorDtoValidator>();
            serviceCollection.AddScoped<IValidator<CreateActorWithMovieDto>, CreateActorWithMovieDtoValidator>();
            serviceCollection.AddScoped<IValidator<ActorDto>, ActorDtoValidator>();
            serviceCollection.AddScoped<IValidator<UpdateActorDto>, UpdateActorDtoValidator>();

            // Authentication.
            serviceCollection.AddScoped<IValidator<LoginRequestDto>, LoginRequestDtoValidator>();
            serviceCollection.AddScoped<IValidator<RegistrationRequestDto>, RegistrationRequestDtoValidator>();

            // Common.
            serviceCollection.AddScoped<IValidator<PaginationRequestDto>, PaginationRequestDtoValidator>();

            // Genre.
            serviceCollection.AddScoped<IValidator<CreateGenreDto>, CreateGenreDtoValidator>();
            serviceCollection.AddScoped<IValidator<CreateGenreWithMovieDto>, CreateGenreWithMovieDtoValidator>();
            serviceCollection.AddScoped<IValidator<GenreDto>, GenreDtoValidator>();
            serviceCollection.AddScoped<IValidator<UpdateGenreDto>, UpdateGenreDtoValidator>();

            // Movie.
            serviceCollection.AddScoped<IValidator<CreateMovieWithMovieDetailsDto>, CreateMovieWithMovieDetailsDtoValidator>();
            serviceCollection.AddScoped<IValidator<CreateMovieWithMovieDetailsAndGenresDto>, CreateMovieWithMovieDetailsAndGenresDtoValidator>();
            serviceCollection.AddScoped<IValidator<MovieDto>, MovieDtoValidator>();
            serviceCollection.AddScoped<IValidator<UpdateMovieDto>, UpdateMovieDtoValidator>();
            serviceCollection.AddScoped<IValidator<UpdateMovieWithMovieDetailsDto>, UpdateMovieWithMovieDetailsDtoValidator>();
            serviceCollection.AddScoped<IValidator<UpdateMovieGenresDto>, UpdateMovieGenresDtoValidator>();
            serviceCollection.AddScoped<IValidator<UpdateMovieYearDto>, UpdateMovieYearDtoValidator>();
            serviceCollection.AddScoped<IValidator<UpdateMovieDurationDto>, UpdateMovieDurationDtoValidator>();

            // MovieDetails.
            serviceCollection.AddScoped<IValidator<MovieDetailsDto>, MovieDetailsDtoValidator>();
            serviceCollection.AddScoped<IValidator<UpdateMovieDetailsDto>, UpdateMovieDetailsDtoValidator>();
            serviceCollection.AddScoped<IValidator<UpdateMovieDetailsBudgetDto>, UpdateMovieDetailsBudgetDtoValidator>();

            // Review.
            serviceCollection.AddScoped<IValidator<CreateReviewDto>, CreateReviewDtoValidator>();
            serviceCollection.AddScoped<IValidator<ReviewDto>, ReviewDtoValidator>();
            serviceCollection.AddScoped<IValidator<UpdateReviewDto>, UpdateReviewDtoValidator>();
            return serviceCollection;
        }
    }
}
