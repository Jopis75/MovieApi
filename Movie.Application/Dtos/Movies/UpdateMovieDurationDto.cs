namespace Movie.Application.Dtos.Movies
{
    public record class UpdateMovieDurationDto
    {
        public int Id { get; set; }

        public int Duration { get; set; }
    }
}
