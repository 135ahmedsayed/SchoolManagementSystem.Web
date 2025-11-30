using Domain.Models.SchoolEntity;
using Microsoft.AspNetCore.Identity;

namespace Domain.Models.IdentityModule;
public class User : IdentityUser<int>
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Role { get; set; } = string.Empty;

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public Teacher? Teacher { get; set; }
    public Student? Student { get; set; }
    public Employee? Employee { get; set; }
}
