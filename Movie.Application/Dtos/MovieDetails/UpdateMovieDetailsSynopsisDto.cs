namespace Movie.Application.Dtos.MovieDetails
{
    public record class UpdateMovieDetailsSynopsisDto
    {
        public int Id { get; set; }

        public string? Synopsis { get; set; }
    }
}
