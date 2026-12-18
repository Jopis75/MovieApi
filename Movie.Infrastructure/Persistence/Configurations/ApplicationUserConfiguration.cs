using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Movie.Domain.Entities;

namespace Movie.Infrastructure.Persistence.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> entityTypeBuilder)
        {
            var passwordHasher = new PasswordHasher<ApplicationUser>();

            entityTypeBuilder.HasData(
                new ApplicationUser
                {
                    Id = "bc5df979-8ccd-4316-8269-a778b6df1f7a",
                    FirstName = "Johan",
                    LastName = "Steinrud",
                    UserName = "johan.steinrud@gmail.com",
                    NormalizedUserName = "JOHAN.STEINRUD@GMAIL.COM",
                    Email = "johan.steinrud@gmail.com",
                    NormalizedEmail = "JOHAN.STEINRUD@GMAIL.COM",
                    EmailConfirmed = true,
                    PasswordHash = passwordHasher.HashPassword(new ApplicationUser(), "0T*^aBLo)(k89nYt")
                }
            );
        }
    }
}
