using AutoMapper;
using Movie.Application.Dtos.Actors;
using Movie.Application.Dtos.Genres;
using Movie.Application.Dtos.Identity;
using Movie.Application.Dtos.MovieActors;
using Movie.Application.Dtos.MovieDetails;
using Movie.Application.Dtos.MovieGenres;
using Movie.Application.Dtos.Movies;
using Movie.Application.Dtos.Reviews;
using Movie.Domain.Entities;

namespace Movie.Application.Profiles
{
    public class MovieProfile : Profile
    {
        public MovieProfile()
        {
            // Actor.
            CreateMap<Actor, CreateActorDto>().ReverseMap();
            CreateMap<Actor, CreateActorWithMovieDto>().ReverseMap();
            CreateMap<Actor, ActorDto>().ReverseMap();
            CreateMap<Actor, ActorWithMoviesDto>().ReverseMap();
            CreateMap<Actor, ActorWithMoviesDto>()
                .ForMember(actorWithMoviesDto => actorWithMoviesDto.Movies,
                    cfg => cfg.MapFrom(actor => actor.MovieActors.Select(movieActor => movieActor.Movie).ToList()));
            CreateMap<Actor, UpdateActorDto>().ReverseMap();

            // ApplicationUser.
            CreateMap<ApplicationUser, ApplicationUserDto>().ReverseMap();

            // Genre.
            CreateMap<Genre, CreateGenreDto>().ReverseMap();
            CreateMap<Genre, CreateGenreWithMovieDto>().ReverseMap();
            CreateMap<Genre, GenreDto>().ReverseMap();
            CreateMap<Genre, UpdateGenreDto>().ReverseMap();

            // Movie.
            CreateMap<Movie.Domain.Entities.Movie, CreateMovieDto>().ReverseMap();
            CreateMap<Movie.Domain.Entities.Movie, CreateMovieWithMovieDetailsDto>().ReverseMap();
            CreateMap<Movie.Domain.Entities.Movie, CreateMovieWithMovieDetailsAndGenresDto>().ReverseMap();
            CreateMap<Movie.Domain.Entities.Movie, MovieDto>().ReverseMap();
            CreateMap<Movie.Domain.Entities.Movie, MovieDetailDto>().ReverseMap();
            CreateMap<Movie.Domain.Entities.Movie, MovieDetailDto>()
                .ForMember(movieDetailDto => movieDetailDto.Actors,
                    cfg => cfg.MapFrom(movie => movie.MovieActors.Select(movieActor => movieActor.Actor).ToList()))
                .ForMember(movieDetailDto => movieDetailDto.Genres,
                    cfg => cfg.MapFrom(movie => movie.MovieGenres.Select(movieGenre => movieGenre.Genre).ToList()));
            CreateMap<Movie.Domain.Entities.Movie, UpdateMovieWithMovieDetailsDto>().ReverseMap();

            // MovieActor.
            CreateMap<MovieActor, CreateActorWithMovieDto>().ReverseMap();
            CreateMap<MovieActor, MovieActorDto>().ReverseMap();

            // MovieDetails.
            CreateMap<MovieDetails, CreateMovieWithMovieDetailsDto>().ReverseMap();
            CreateMap<MovieDetails, CreateMovieWithMovieDetailsAndGenresDto>().ReverseMap();
            CreateMap<MovieDetails, MovieDetailsDto>().ReverseMap();
            CreateMap<MovieDetails, UpdateMovieDetailsDto>().ReverseMap();
            CreateMap<MovieDetails, UpdateMovieWithMovieDetailsDto>().ReverseMap();
            CreateMap<UpdateMovieWithMovieDetailsDto, MovieDetails>()
                .ForMember(movieDetails => movieDetails.Id,
                    cfg => cfg.MapFrom(updateMovieDto => updateMovieDto.MovieDetailsId));

            // MovieGenre.
            CreateMap<MovieGenre, CreateGenreWithMovieDto>().ReverseMap();
            CreateMap<MovieGenre, MovieGenreDto>().ReverseMap();

            // Review.
            CreateMap<Review, CreateReviewDto>().ReverseMap();
            CreateMap<Review, ReviewDto>().ReverseMap();
            CreateMap<Review, UpdateReviewDto>().ReverseMap();
        }
    }
}
