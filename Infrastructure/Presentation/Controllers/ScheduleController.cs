using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction.Common;
using ServicesAbstraction.Contracts;
using Shared.DTOs.Auth;
using Shared.DTOs.Schedule;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Admin + "," + UserRoles.Receptionist)]
public class ScheduleController(IScheduleService service) 
    : ApiBaseController
{
    [HttpPost]
    public async Task<ActionResult<ScheduleResponseDto>> CreateSchedule([FromBody] CreateScheduleDto dto , CancellationToken cancellationToken = default)
    {
        var s = await service.CreateScheduleAsync(dto , cancellationToken);
        return HandleResult(Result<ScheduleResponseDto>.Ok(s))!;
    }
}
