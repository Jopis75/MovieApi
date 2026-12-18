namespace Movie.Application.Dtos.Identity
{
    public record class LoginRequestDto
    {
        public bool LockoutOnFailure { get; set; }

        public string? UserName { get; set; }

        public string? Password { get; set; }
    }
}
