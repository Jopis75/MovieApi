using Movie.Application.Dtos.Actors;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Genres;
using Movie.Application.Dtos.MovieDetails;
using Movie.Application.Dtos.Reviews;

namespace Movie.Application.Dtos.Movies
{
    public record class MovieDetailDto : DtoBase
    {
        public string? Title { get; set; }

        public int Year { get; set; }

        public int Duration { get; set; }

        public MovieDetailsDto? MovieDetails { get; set; }

        public List<GenreDto> Genres { get; set; } = [];

        public List<ActorDto> Actors { get; set; } = [];

        public List<ReviewDto> Reviews { get; set; } = [];
    }
}
