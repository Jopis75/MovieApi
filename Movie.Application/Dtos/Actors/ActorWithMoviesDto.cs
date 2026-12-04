using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Movies;

namespace Movie.Application.Dtos.Actors
{
    public record class ActorWithMoviesDto : DtoBase
    {
        public string? Name { get; set; }

        public int BirthYear { get; set; }

        public List<MovieDto> Movies { get; set; } = [];
    }
}
