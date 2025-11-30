using Shared.DTOs.Auth;
using Shared.DTOs.User;

namespace ServicesAbstraction.Contracts;
//role Admin, Receptionist
public interface IUserService
{
    Task<UserResponseDto> CreateUserAsync(UserRequestDto userRequestDto);
    Task<UserResponseDto> GetByIdAsync(int id);
    Task<UserResponseDto> GetByEmailAsync(string email);
    Task<bool> CheckPasswordAsync(UserRequestDto user, string password);
    Task<bool> ResetPasswordAsync(LoginRequestDto dto);
}
