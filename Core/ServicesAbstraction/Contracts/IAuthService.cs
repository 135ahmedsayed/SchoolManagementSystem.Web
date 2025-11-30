using Shared.DTOs.Auth;

namespace ServicesAbstraction.Contracts;
//role Addmin
public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);

}
