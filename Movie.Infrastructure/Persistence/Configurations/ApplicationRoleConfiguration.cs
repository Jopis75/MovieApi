using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Movie.Domain.Entities;

namespace Movie.Infrastructure.Persistence.Configurations
{
    public class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> entityTypeBuilder)
        {
            entityTypeBuilder.HasData(
                new ApplicationRole
                {
                    Id = "7cb1b150-0ac3-441b-a91c-0c70df0ea8c7",
                    Name = "Administrator",
                    NormalizedName = "ADMINISTRATOR"
                },
                new ApplicationRole
                {
                    Id = "f9e06894-3b6c-4e6c-a688-91b637e54727",
                    Name = "User",
                    NormalizedName = "USER"
                }
            );
        }
    }
}
