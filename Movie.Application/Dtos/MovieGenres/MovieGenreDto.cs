using Movie.Application.Dtos.Common;

namespace Movie.Application.Dtos.MovieGenres
{
    public record class MovieGenreDto : DtoBase
    {
        public int GenreId { get; set; }

        public int MovieId { get; set; }
    }
}
