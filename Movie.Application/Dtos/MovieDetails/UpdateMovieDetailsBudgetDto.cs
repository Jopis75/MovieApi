namespace Movie.Application.Dtos.MovieDetails
{
    public record class UpdateMovieDetailsBudgetDto
    {
        public int Id { get; set; }

        public decimal Budget { get; set; }
    }
}
