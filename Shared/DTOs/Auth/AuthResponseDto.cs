namespace Shared.DTOs.Auth;

public class AuthResponseDto
{
#nullable disable
    public string Email { get; set; }
    public string Token { get; set; }
    public string RefreshToken { get; set; }

    public int UserId { get; set; }
}
