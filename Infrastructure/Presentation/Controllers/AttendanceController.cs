using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction.Common;
using ServicesAbstraction.Contracts;
using Shared.DTOs.Attendance;
using Shared.DTOs.Auth;

namespace Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Admin + "," + UserRoles.Teacher + "," + UserRoles.Receptionist )]
public class AttendanceController(IAttendanceService service)
    : ApiBaseController
{
    [HttpPost("mark")]
    public async Task<IActionResult> MarkAttendance([FromBody] AttendanceRequestDto dto)
    {
        var marked = await service.MarkAsync(dto);

        if (!marked)
        {
            return HandleResult(Result.Fail(
                Error.Validation("Attendance.MarkFailed", "Failed to mark attendance")
            ));
        }

        return HandleResult(Result.Ok());
    }


    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<IEnumerable<AttendanceResponseDto>>> GetByStudent(int studentId , CancellationToken cancellationToken = default)
    {
        var attendanceDtos = await service.GetAttendanceByStudentIdAsync(studentId, cancellationToken);

        return HandleResult(Result<IEnumerable<AttendanceResponseDto>>.Ok(attendanceDtos))!;
    }
}
