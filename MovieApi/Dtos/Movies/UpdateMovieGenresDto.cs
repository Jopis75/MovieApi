namespace MovieApi.Dtos.Movies
{
    public record class UpdateMovieGenresDto
    {
        public int Id { get; set; }

        public List<int> GenreIds { get; set; } = [];
    }
}
