using Movie.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;

namespace Movie.Application.Interfaces.Identity
{
    public interface IJwtSecurityService
    {
        Task<JwtSecurityToken> CreateTokenAsync(ApplicationUser applicationUser);
    }
}
