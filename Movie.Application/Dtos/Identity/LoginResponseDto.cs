namespace Movie.Application.Dtos.Identity
{
    public record class LoginResponseDto
    {
        public string? UserId { get; set; }

        public string? UserName { get; set; }

        public string? Email { get; set; }

        public string? JwtSecurityToken { get; set; }
    }
}
