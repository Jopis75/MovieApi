using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Movie.Infrastructure.Persistence.Configurations
{
    public class MovieConfiguration : IEntityTypeConfiguration<Movie.Domain.Entities.Movie>
    {
        public void Configure(EntityTypeBuilder<Movie.Domain.Entities.Movie> builder)
        {
            builder.HasData(
                new Movie.Domain.Entities.Movie
                {
                    Id = 1,
                    Title = "Ted",
                    Year = 2012,
                    Duration = 106,
                    MovieDetailsId = 1
                },
                new Movie.Domain.Entities.Movie
                {
                    Id = 2,
                    Title = "Ted 2",
                    Year = 2015,
                    Duration = 116,
                    MovieDetailsId = 2
                }
            );
        }
    }
}
