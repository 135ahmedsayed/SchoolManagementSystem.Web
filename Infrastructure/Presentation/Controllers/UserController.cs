using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction.Common;
using ServicesAbstraction.Contracts;
using Shared.DTOs.Auth;
using Shared.DTOs.User;

namespace Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Admin + "," + UserRoles.Receptionist)]
public class UserController(IUserService service)
    : ApiBaseController
{
    [HttpPost]
    public async Task<ActionResult<UserResponseDto>> Create([FromBody] UserRequestDto userRequestDto)
    {
        var result = await service.CreateUserAsync(userRequestDto);
        return HandleResult(Result<UserResponseDto>.Ok(result))!;
    }
    [HttpGet]
    [Route("by-email")]
    public async Task<ActionResult<UserResponseDto>> GetByEmail(string email)
    {
        var result = await service.GetByEmailAsync(email);
        return Ok(result); //Done
    }
    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<UserResponseDto>> GetById(int id)
    {
        var result = await service.GetByIdAsync(id);
        return Ok(result);  //Done
    }
    [HttpPost]
    [Route("check-password")]
    public async Task<ActionResult<bool>> CheckPasswordAsync(UserRequestDto user, string password)
    {
        var result = await service.CheckPasswordAsync(user, password);
        return Ok(result); //Done
    }
    [HttpPost("reset-password")]
    public async Task<ActionResult> ResetPassword([FromBody] LoginRequestDto dto)
    {
        var result = await service.ResetPasswordAsync(dto);

        return Ok("Password reset successfully");
    }
}
