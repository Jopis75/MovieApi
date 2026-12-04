using Movie.Application.Dtos.Common;

namespace Movie.Application.Dtos.Actors
{
    public record class ActorDto : DtoBase
    {
        public string? Name { get; set; }

        public int BirthYear { get; set; }
    }
}
