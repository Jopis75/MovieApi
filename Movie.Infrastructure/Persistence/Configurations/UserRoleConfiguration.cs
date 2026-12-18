using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Movie.Infrastructure.Persistence.Configurations
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserRole<string>> entityTypeBuilder)
        {
            entityTypeBuilder.HasData(
                new IdentityUserRole<string>
                {
                    UserId = "bc5df979-8ccd-4316-8269-a778b6df1f7a",
                    RoleId = "7cb1b150-0ac3-441b-a91c-0c70df0ea8c7"
                },
                new IdentityUserRole<string>
                {
                    UserId = "bc5df979-8ccd-4316-8269-a778b6df1f7a",
                    RoleId = "f9e06894-3b6c-4e6c-a688-91b637e54727"
                }
            );
        }
    }
}
