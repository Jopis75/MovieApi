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
                    ConcurrencyStamp = "1248cc79-5df7-44c1-8d7c-dfe64b29e446",
                    Name = "Administrator",
                    NormalizedName = "ADMINISTRATOR"
                },
                new ApplicationRole
                {
                    Id = "f9e06894-3b6c-4e6c-a688-91b637e54727",
                    ConcurrencyStamp = "b43078df-6d9c-40b2-91e6-1f43f07ccae1",
                    Name = "User",
                    NormalizedName = "USER"
                }
            );
        }
    }
}
