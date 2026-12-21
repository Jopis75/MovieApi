using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Movie.Domain.Entities;

namespace Movie.Infrastructure.Persistence.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> entityTypeBuilder)
        {
            entityTypeBuilder.HasData(
                new ApplicationUser
                {
                    Id = "bc5df979-8ccd-4316-8269-a778b6df1f7a",
                    ConcurrencyStamp = "7126c276-7a43-44ba-ba48-b3bca4995da6",
                    SecurityStamp = "fb5a7cf8-f22d-4bf7-9d62-ddc54acd143d",
                    FirstName = "Johan",
                    LastName = "Steinrud",
                    UserName = "johan.steinrud@gmail.com",
                    NormalizedUserName = "JOHAN.STEINRUD@GMAIL.COM",
                    Email = "johan.steinrud@gmail.com",
                    NormalizedEmail = "JOHAN.STEINRUD@GMAIL.COM",
                    EmailConfirmed = true,
                    PasswordHash = "AQAAAAIAAYagAAAAEBJSo7e0oJ6F7bh/LNrSZ7zpfJ0d0RLuRfdDimU0u2yHhPQH6BJV63WpL9RLwKr7wA=="
                }
            );
        }
    }
}
