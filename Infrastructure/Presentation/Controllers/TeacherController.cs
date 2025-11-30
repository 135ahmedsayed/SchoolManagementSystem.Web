using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction.Common;
using ServicesAbstraction.Contracts;
using Shared.DTOs.Auth;
using Shared.DTOs.Teacher;

namespace Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Admin + "," + UserRoles.Receptionist)]
public class TeacherController(ITeacherService service) 
    : ApiBaseController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeacherResponseDto>>> GetAllTeachers(CancellationToken cancellationToken = default)
    {
        var teachers = await service.GetAllTeacherAsync(cancellationToken);
        return Ok(teachers);
    }
    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<TeacherResponseDto>> GetById(int id , CancellationToken cancellationToken = default)
    {
        var result = await service.GetTeacherByIdAsync(id, cancellationToken);
        return Ok(result);
    }
    [HttpPost]
    public async Task<ActionResult<TeacherResponseDto>> Create([FromBody] CreateTeacherDto dto , CancellationToken cancellationToken = default)
    {
        var result = await service.CreateTeacherAsync(dto, cancellationToken);
        return HandleResult(Result<TeacherResponseDto>.Ok(result))!;
    }
    [HttpPut]
    [Route("{id:int}")]
    public async Task<ActionResult<TeacherResponseDto>> Update(int id, [FromBody] UpdateTeacherDto dto , CancellationToken cancellationToken = default)
    {
        var result = await service.UpdateTeacherAsync(id, dto, cancellationToken);
        return HandleResult(Result<TeacherResponseDto>.Ok(result))!;
    }
    [HttpDelete]
    [Route("{id:int}")]
    public async Task<IActionResult> Delete(int id , CancellationToken cancellationToken = default)
    {
        var result = await service.DeleteTeacherAsync(id, cancellationToken);
        if (result)
            return NoContent();
        return HandleResult(Result.Fail(
            Error.NotFound("Teacher.DeleteFailed", "Failed to delete Teacher")
        ));
    }
    [HttpPost]
    [Route("{teacherId:int}/department/{departmentId:int}")]
    public async Task<ActionResult<bool>> AddExamResult(int teacherId, int departmentId , CancellationToken cancellationToken = default)
    {
        var result = await service.AssignToDepartmentAsync(teacherId, departmentId, cancellationToken);
        return HandleResult(Result<bool>.Ok(result))!;
    }
}
