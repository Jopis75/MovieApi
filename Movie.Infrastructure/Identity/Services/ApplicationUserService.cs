using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Identity;
using Movie.Application.Enums;
using Movie.Application.Interfaces.Identity;
using Movie.Domain.Entities;

namespace Movie.Infrastructure.Identity.Services
{
    public class ApplicationUserService(UserManager<ApplicationUser> userManager, IMapper mapper, ILogger<ApplicationUserService> logger) : IApplicationUserService
    {
        public async Task<HttpResponseDto<ApplicationUserDto>> ReadAllAsync()
        {
            try
            {
                var applicationUsers = await userManager.GetUsersInRoleAsync(Role.User.ToString());

                return new HttpResponseDto<ApplicationUserDto>(applicationUsers.Select(mapper.Map<ApplicationUserDto>).ToArray(), StatusCodes.Status200OK);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public async Task<HttpResponseDto<ApplicationUserDto>> ReadByIdAsync(string id)
        {
            try
            {
                var applicationUser = await userManager.FindByIdAsync(id);

                if (applicationUser == null)
                {
                    var ex = new ArgumentException($"Could not find ApplicationUser with Id {id}.");
                    logger.LogError(ex, ex.Message);
                    return new HttpResponseDto<ApplicationUserDto>(ex.Message, StatusCodes.Status404NotFound);
                }

                return new HttpResponseDto<ApplicationUserDto>(mapper.Map<ApplicationUserDto>(applicationUser), StatusCodes.Status200OK);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw;
            }
        }
    }
}
