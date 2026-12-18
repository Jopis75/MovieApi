using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Movie.Application.Dtos.Common;
using Movie.Application.Dtos.Identity;
using Movie.Application.Interfaces.Identity;
using Movie.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;

namespace Movie.Infrastructure.Identity.Services
{
    public class AuthenticationService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtSecurityService jwtSecurityService,
        IValidator<LoginRequestDto> loginRequestDtoValidator,
        //IValidator<RegistrationRequestDto> registrationRequestDtoValidator,
        ILogger<AuthenticationService> logger) : IAuthenticationService
    {
        public async Task<HttpResponseDto<LoginResponseDto>> LoginAsync(LoginRequestDto loginRequestDto, CancellationToken cancellationToken)
        {
            try
            {
                if (loginRequestDto == null)
                {
                    var ex = new ArgumentException(nameof(loginRequestDto));
                    logger.LogError(ex, ex.Message);
                    return new HttpResponseDto<LoginResponseDto>(ex.Message, StatusCodes.Status400BadRequest);
                }

                var validationResult = await loginRequestDtoValidator.ValidateAsync(loginRequestDto, cancellationToken);

                if (!validationResult.IsValid)
                {
                    var ex = new ValidationException(validationResult.Errors);
                    logger.LogError(ex, ex.Message);
                    return new HttpResponseDto<LoginResponseDto>(ex.Message, StatusCodes.Status400BadRequest);
                }

                var applicationUser = await userManager.FindByEmailAsync(loginRequestDto.UserName!);

                if (applicationUser == null)
                {
                    var ex = new ArgumentException($"Could not find ApplicationUser with UserName {loginRequestDto.UserName}.");
                    logger.LogError(ex, ex.Message);
                    return new HttpResponseDto<LoginResponseDto>(ex.Message, StatusCodes.Status404NotFound);
                }

                var signInResult = await signInManager.CheckPasswordSignInAsync(applicationUser, loginRequestDto.Password!, loginRequestDto.LockoutOnFailure);

                if (!signInResult.Succeeded)
                {
                    string message;

                    if (signInResult.IsLockedOut)
                    {
                        message = $"The user {loginRequestDto.UserName} is locked out.";
                    }
                    else if (signInResult.IsNotAllowed)
                    {
                        message = $"The user {loginRequestDto.UserName} is not allowed to sign-in.";
                    }
                    else if (signInResult.RequiresTwoFactor)
                    {
                        message = $"The user {loginRequestDto.UserName} requires two factor authentication.";
                    }
                    else
                    {
                        message = $"The user {loginRequestDto.UserName} failed to sign-in.";
                    }

                    var ex = new ArgumentException(message);
                    logger.LogError(ex, ex.Message);
                    return new HttpResponseDto<LoginResponseDto>(ex.Message, StatusCodes.Status401Unauthorized);
                }

                var jwtSecurityToken = await jwtSecurityService.CreateTokenAsync(applicationUser);

                var loginResponseDto = new LoginResponseDto
                {
                    UserId = applicationUser.Id,
                    UserName = applicationUser.UserName,
                    Email = applicationUser.Email,
                    JwtSecurityToken = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken)
                };

                return new HttpResponseDto<LoginResponseDto>(loginResponseDto, StatusCodes.Status200OK);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return new HttpResponseDto<LoginResponseDto>(ex.Message, StatusCodes.Status500InternalServerError);
            }
        }

        public Task<HttpResponseDto<RegistrationResponseDto>> RegisterAsync(RegistrationRequestDto registrationRequestDto, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
