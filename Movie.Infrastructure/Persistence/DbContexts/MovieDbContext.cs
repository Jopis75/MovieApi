using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Movie.Domain.Entities;
using Movie.Infrastructure.Persistence.Configurations;

namespace Movie.Infrastructure.Persistence.DbContexts
{
    public class MovieDbContext(DbContextOptions<MovieDbContext> options) : IdentityDbContext<ApplicationUser, ApplicationRole, string>(options)
    {
        public DbSet<Actor> Actors { get; set; }

        public DbSet<Genre> Genres { get; set; }

        public DbSet<Movie.Domain.Entities.Movie> Movies { get; set; }

        public DbSet<MovieActor> MovieActors { get; set; }

        public DbSet<MovieDetails> MovieDetails { get; set; }

        public DbSet<MovieGenre> MovieGenres { get; set; }

        public DbSet<Review> Reviews { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Actor.
            modelBuilder
                .Entity<Actor>()
                .ToTable("Actor");
            modelBuilder
                .Entity<Actor>()
                .HasKey(actor => actor.Id);
            modelBuilder
                .Entity<Actor>()
                .Property(actor => actor.Name)
                .IsRequired();

            // Genre.
            modelBuilder
                .Entity<Genre>()
                .ToTable("Genre");
            modelBuilder
                .Entity<Genre>()
                .HasKey(genre => genre.Id);
            modelBuilder
                .Entity<Genre>()
                .Property(genre => genre.Name)
                .IsRequired();

            // Movie.
            modelBuilder
                .Entity<Movie.Domain.Entities.Movie>()
                .ToTable("Movie");
            modelBuilder
                .Entity<Movie.Domain.Entities.Movie>()
                .HasKey(movie => movie.Id);
            modelBuilder
                .Entity<Movie.Domain.Entities.Movie>()
                .HasOne(movie => movie.MovieDetails)
                .WithOne(movieDetails => movieDetails.Movie)
                .HasForeignKey<Movie.Domain.Entities.Movie>(movie => movie.MovieDetailsId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            modelBuilder
                .Entity<Movie.Domain.Entities.Movie>()
                .HasMany(movie => movie.Reviews)
                .WithOne(review => review.Movie)
                .HasForeignKey(review => review.MovieId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            modelBuilder
                .Entity<Movie.Domain.Entities.Movie>()
                .Property(movie => movie.Title)
                .IsRequired();

            // MovieActor.
            modelBuilder
                .Entity<MovieActor>()
                .ToTable("MovieActor");
            modelBuilder
                .Entity<MovieActor>()
                .HasKey(movieActor => movieActor.Id);
            modelBuilder
                .Entity<MovieActor>()
                .HasOne(movieActor => movieActor.Movie)
                .WithMany(movie => movie.MovieActors)
                .HasForeignKey(movieActor => movieActor.MovieId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            modelBuilder
                .Entity<MovieActor>()
                .HasOne(movieActor => movieActor.Actor)
                .WithMany(actor => actor.MovieActors)
                .HasForeignKey(movieActor => movieActor.ActorId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            // MovieDetails.
            modelBuilder
                .Entity<MovieDetails>()
                .ToTable("MovieDetails");
            modelBuilder
                .Entity<MovieDetails>()
                .HasKey(movieDetails => movieDetails.Id);
            modelBuilder
                .Entity<MovieDetails>()
                .Property(movieDetails => movieDetails.Budget)
                .HasPrecision(18, 2);
            modelBuilder
                .Entity<MovieDetails>()
                .Property(movieDetails => movieDetails.Synopsis)
                .IsRequired();
            modelBuilder
                .Entity<MovieDetails>()
                .Property(movieDetails => movieDetails.Language)
                .IsRequired();

            // MovieGenre.
            modelBuilder
                .Entity<MovieGenre>()
                .ToTable("MovieGenre");
            modelBuilder
                .Entity<MovieGenre>()
                .HasKey(movieGenre => movieGenre.Id);
            modelBuilder
                .Entity<MovieGenre>()
                .HasOne(movieGenre => movieGenre.Movie)
                .WithMany(movie => movie.MovieGenres)
                .HasForeignKey(movieGenre => movieGenre.MovieId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            modelBuilder
                .Entity<MovieGenre>()
                .HasOne(movieGenre => movieGenre.Genre)
                .WithMany(genre => genre.MovieGenres)
                .HasForeignKey(movieGenre => movieGenre.GenreId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            // Review.
            modelBuilder
                .Entity<Review>()
                .ToTable("Review");
            modelBuilder
                .Entity<Review>()
                .HasKey(review => review.Id);
            modelBuilder
                .Entity<Review>()
                .HasOne(review => review.Movie)
                .WithMany(movie => movie.Reviews)
                .HasForeignKey(review => review.MovieId);
            modelBuilder
                .Entity<Review>()
                .Property(review => review.ReviewerName)
                .IsRequired();
            modelBuilder
                .Entity<Review>()
                .Property(review => review.Comment)
                .IsRequired();

            // Configurations.
            modelBuilder.ApplyConfiguration(new ActorConfiguration());
            modelBuilder.ApplyConfiguration(new GenreConfiguration());
            modelBuilder.ApplyConfiguration(new MovieConfiguration());
            modelBuilder.ApplyConfiguration(new MovieActorConfiguration());
            modelBuilder.ApplyConfiguration(new MovieDetailsConfiguration());
            modelBuilder.ApplyConfiguration(new MovieGenreConfiguration());
            modelBuilder.ApplyConfiguration(new ReviewConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicationUserConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicationRoleConfiguration());
            modelBuilder.ApplyConfiguration(new UserRoleConfiguration());
        }
    }
}
