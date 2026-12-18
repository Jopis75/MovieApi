using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Identity;

namespace Movie.Application.Interfaces.Identity
{
    public interface IApplicationUserService
    {
        Task<HttpResponseDto<ApplicationUserDto>> ReadAllAsync();

        Task<HttpResponseDto<ApplicationUserDto>> ReadByIdAsync(string id);
    }
}
