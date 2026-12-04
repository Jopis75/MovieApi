using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Movies;

namespace Movie.Application.Dtos.Reviews
{
    public record class ReviewWithMovieDto : DtoBase
    {
        public string? ReviewerName { get; set; }

        public string? Comment { get; set; }

        public int Rating { get; set; }

        public MovieDto? Movie { get; set; }
    }
}
