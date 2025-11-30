using System.Security.Claims;
using System.Text;
using Domain.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shared.DTOs.Auth;
using Shared.DTOs.Jwt;
using System.IdentityModel.Tokens.Jwt;
using ServicesAbstraction.Common;

namespace Services.ServicesImplement;
public class AuthService(UserManager<User> userManager , IOptions<JwtOptions> options) : IAuthService
{
    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        //Chaeck email and password
        var user = await userManager.FindByEmailAsync(dto.Email);
        var roles = await userManager.GetRolesAsync(user!);
        if (user is null)
            throw new UnauthorizedException();
        var isPasswordValid = await userManager.CheckPasswordAsync(user, dto.Password);
        if (!isPasswordValid)
            throw new UnauthorizedException();
        return new AuthResponseDto()
        {
            Email = user.Email,
            UserId = user.Id,
            RefreshToken = "dummy_refresh_token",
            Token = await CreateTokenAsync(user),
        };
    }
    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        var user = new User()
        {
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Role = dto.role,
            UserName = dto.Email,
        };
        var result = await userManager.CreateAsync(user, dto.Password);
        if(!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            throw new ValidationExceptions(errors);
        }
        var roles = await userManager.GetRolesAsync(user);
        return new AuthResponseDto()
        {
            Email = user.Email,
            UserId = user.Id,
            RefreshToken = "dummy_refresh_token",
            Token = await CreateTokenAsync(user),
        };
    }

    //token ==> encrypted string 
    private async Task<string> CreateTokenAsync(User user)
    {
        //catch options
        var jwtOptions = options.Value;
        // Implement JWT token generation logic here
        // 1. Create Claims
        var claims = new List<Claim>()
        {
            new Claim(ClaimTypes.Name , user.UserName!),
            new Claim(ClaimTypes.Email ,user.Email!)
        };
        // get Roles
        var roles = await userManager.GetRolesAsync(user);
        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));
        //create secret key
        //c4f7f3e464f82499028c0f41ec76b47397ce0832d12a41152fe3fb848bc4b195
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey));
        var Algorithm = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        //create token 
        var tokenDescriptor = new JwtSecurityToken(issuer: jwtOptions.Issuer, audience: jwtOptions.Audience, claims: claims, expires: DateTime.UtcNow.AddMinutes(jwtOptions.DurationInMinutes), signingCredentials: Algorithm);
        return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
    }
}
