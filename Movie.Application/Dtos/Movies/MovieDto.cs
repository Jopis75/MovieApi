using Movie.Application.Dtos.Common;

namespace Movie.Application.Dtos.Movies
{
    public record class MovieDto : DtoBase
    {
        public string? Title { get; set; }

        public int Year { get; set; }

        public int Duration { get; set; }
    }
}
