namespace Domain.Models.IdentityModule;

public class RefreshToken
{
    public int Id { get; set; }
    public string Token { get; set; } = null!;
    public DateTime Expires { get; set; }
    public bool IsRevoked { get; set; } = false;
    public DateTime Created { get; set; } = DateTime.UtcNow;
    public string? CreatedByIp { get; set; }

    public int AppUserId { get; set; }
    public User AppUser { get; set; } = null!;
}
