using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction.Common;
using ServicesAbstraction.Contracts;
using Shared.DTOs.Auth;

namespace Presentation.Controllers;

public class AuthController(IAuthService service)
   : ApiBaseController
{
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginRequestDto dto)
    {
        return HandleResult(Result<AuthResponseDto>.Ok(await service.LoginAsync(dto)))!; //Done

    }
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterRequestDto dto)
    {
        var registerResult = await service.RegisterAsync(dto);
        return HandleResult(Result<AuthResponseDto>.Ok(registerResult))!; //Done
    }
}
