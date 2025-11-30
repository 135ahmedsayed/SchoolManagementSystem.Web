namespace Shared.DTOs.Auth;
public class RegisterRequestDto
{
#nullable disable
    public string Email { get; set; }
    public string Password { get; set; }
    public string role { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

}
