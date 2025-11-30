
using Domain.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Shared.DTOs.Auth;
using Shared.DTOs.User;

namespace Services.ServicesImplement;
public class UserService(IMapper mapper , UserManager<User> userManager , RoleManager<Role> roleManager) : IUserService
{
    public async Task<UserResponseDto> CreateUserAsync(UserRequestDto userRequestDto)
    { 
        var us = mapper.Map<User>(userRequestDto);
        var result = await userManager.CreateAsync(us, userRequestDto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            throw new ValidationExceptions(errors);
        }
        if (!await roleManager.RoleExistsAsync(userRequestDto.Role))
        {
            var roleResult = await roleManager.CreateAsync(new Role { Name = userRequestDto.Role });
            if (!roleResult.Succeeded)
            {
                var errors = roleResult.Errors.Select(e => e.Description).ToList();
                throw new ValidationExceptions(errors);
            }
        }
        await userManager.AddToRoleAsync(us, userRequestDto.Role);
        return mapper.Map<UserResponseDto>(us);
    }
    public async Task<bool> CheckPasswordAsync(UserRequestDto user, string password)
    {
        var us = mapper.Map<User>(user);
        return await userManager.CheckPasswordAsync(us, password);
    }


    public async Task<UserResponseDto> GetByEmailAsync(string email)
    => await userManager.FindByEmailAsync(email) is null ? throw new UserByEmailNotFoundException(email) 
        : mapper.Map<UserResponseDto>(await userManager.FindByEmailAsync(email));
    
    public async Task<UserResponseDto> GetByIdAsync(int id)
    => await userManager.FindByIdAsync(id.ToString()) is null ? throw new UserNotFoundException(id) 
        : mapper.Map<UserResponseDto>(await userManager.FindByIdAsync(id.ToString()));

    public async Task<bool> ResetPasswordAsync(LoginRequestDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            throw new UserByEmailNotFoundException(dto.Email);
        var hasPassword = await userManager.HasPasswordAsync(user);

        if (hasPassword)
        {
            // امسح القديم
            var remove = await userManager.RemovePasswordAsync(user);
            if (!remove.Succeeded)
                throw new ValidationExceptions(remove.Errors.Select(e => e.Description));
        }
        var result = await userManager.AddPasswordAsync(user, dto.Password);

        if (!result.Succeeded)
            throw new ValidationExceptions(result.Errors.Select(e => e.Description));

        return true;
    }
}
