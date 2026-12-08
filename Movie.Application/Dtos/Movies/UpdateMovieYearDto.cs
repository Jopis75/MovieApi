namespace Movie.Application.Dtos.Movies
{
    public record class UpdateMovieYearDto
    {
        public int Id { get; init; }

        public int Year { get; init; }
    }
}
