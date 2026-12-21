using Microsoft.AspNetCore.Mvc;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Identity;
using Movie.Application.Interfaces.Identity;

namespace Movie.Api.Controllers
{
    [Route("api/[controller]")]
    [Asp.Versioning.ApiVersion("1.0")]
    [Asp.Versioning.ApiVersion("2.0")]
    [ApiController]
    public class AuthenticationController(IAuthenticationService authenticationService) : ControllerBase
    {
        [HttpPost]
        [Route("LoginAsync")]
        [ProducesResponseType(typeof(HttpResponseDto<LoginResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequestDto loginRequestDto)
        {
            var httpResponseDto = await authenticationService.LoginAsync(loginRequestDto, CancellationToken.None);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }
    }
}
