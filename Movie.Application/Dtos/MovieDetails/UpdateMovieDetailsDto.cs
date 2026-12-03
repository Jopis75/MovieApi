namespace Movie.Application.Dtos.MovieDetails
{
    public record class UpdateMovieDetailsDto
    {
        public int MovieId { get; set; }

        public string? Synopsis { get; set; }

        public string? Language { get; set; }

        public decimal Budget { get; set; }
    }
}
