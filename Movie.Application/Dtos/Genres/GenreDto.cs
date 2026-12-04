using Movie.Application.Dtos.Common;

namespace Movie.Application.Dtos.Genres
{
    public record class GenreDto : DtoBase
    {
        public string? Name { get; set; }
    }
}
