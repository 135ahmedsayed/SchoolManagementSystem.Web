using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction.Common;
using ServicesAbstraction.Contracts;
using Shared.DTOs.Auth;
using Shared.DTOs.ClassRoom;

namespace Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Admin + "," + UserRoles.Receptionist)]
public class ClassRoomController(IClassRoomService service)
    : ApiBaseController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClassRoomResponseDto>>> GetAll(CancellationToken cancellationToken = default)
    {
        var result = await service.GetAllClassRoomAsync(cancellationToken);
        return Ok(result); //Done
    }
    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<ClassRoomResponseDto>> GetById(int id , CancellationToken cancellationToken = default)
    {
        var result = await service.GetClassRoomByIdAsync(id , cancellationToken);
        return Ok(result); //Done
    }
    [HttpPost]
    public async Task<ActionResult<ClassRoomResponseDto>> Create([FromBody] CreateAndUpdateClassRoomDto dto , CancellationToken cancellationToken = default)
    {
        var result = await service.CreateClassRoomAsync(dto , cancellationToken);
        return HandleResult(Result<ClassRoomResponseDto>.Ok(result))!; //Done
    }
    [HttpPut]
    [Route("{id:int}")]
    public async Task<ActionResult<ClassRoomResponseDto>> Update(int id, [FromBody] CreateAndUpdateClassRoomDto dto  , CancellationToken cancellationToken = default)
    {
        var result = await service.UpdateClassRoomAsync(id, dto , cancellationToken);
        return HandleResult(Result<ClassRoomResponseDto>.Ok(result))!; //Done
    }
    [HttpDelete]
    [Route("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        var result = await service.DeleteClassRoomAsync(id, cancellationToken);
        if (result)
            return NoContent();
        return HandleResult(Result.Fail(
            Error.NotFound("ClassRoom.DeleteFailed", "Failed to delete class room")
        )); //Done
    }
    [HttpPost]
    [Route("{classId:int}/assign-students")]
    public async Task<IActionResult> AssignStudents(int classId, [FromQuery] List<int> studentIds , CancellationToken cancellationToken = default)
    {
        var result = await service.AssignStudentsAsync(classId, studentIds , cancellationToken);
        if (result)
            return NoContent();
        return HandleResult(Result.Fail(
            Error.Validation("ClassRoom.AssignStudentsFailed", "Failed to assign students to class room")
        ));
    }
}
