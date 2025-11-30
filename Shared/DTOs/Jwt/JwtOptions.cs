namespace Shared.DTOs.Jwt;
public class JwtOptions
{
#nullable disable
    public string SecretKey { get; set; }
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public int DurationInMinutes { get; set; }
}
