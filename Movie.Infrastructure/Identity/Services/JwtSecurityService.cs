using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Movie.Application.Interfaces.Identity;
using Movie.Application.Models;
using Movie.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Movie.Infrastructure.Identity.Services
{
    public class JwtSecurityService(UserManager<ApplicationUser> userManager, IOptions<JwtSettings> jwtSettings) : IJwtSecurityService
    {
        public async Task<JwtSecurityToken> CreateTokenAsync(ApplicationUser applicationUser)
        {
            try
            {
                var userClaims = await userManager.GetClaimsAsync(applicationUser);

                var roleClaims = (await userManager
                    .GetRolesAsync(applicationUser))
                    .Select(role => new Claim(ClaimTypes.Role, role))
                    .ToList();

                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, applicationUser.UserName ?? String.Empty),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Email, applicationUser.Email ?? String.Empty),
                    new Claim("uid", applicationUser.Id)
                }
                .Union(userClaims)
                .Union(roleClaims);

                var symmetricSecuritykey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Value.Key!));
                var signingCredentials = new SigningCredentials(symmetricSecuritykey, SecurityAlgorithms.HmacSha256);

                return new JwtSecurityToken(
                    issuer: jwtSettings.Value.Issuer,
                    audience: jwtSettings.Value.Audience,
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(jwtSettings.Value.DurationInMinutes),
                    signingCredentials: signingCredentials
                );
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
