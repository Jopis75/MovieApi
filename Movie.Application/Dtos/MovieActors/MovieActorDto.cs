using Movie.Application.Dtos.Common;

namespace Movie.Application.Dtos.MovieActors
{
    public record class MovieActorDto : DtoBase
    {
        public int MovieId { get; set; }

        public int ActorId { get; set; }
    }
}
