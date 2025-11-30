using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction.Common;
using ServicesAbstraction.Contracts;
using Shared.DTOs.Auth;
using Shared.DTOs.Student;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Admin + UserRoles.Receptionist)]
public class StudentController(IStudentService service)
    : ApiBaseController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentResponseDto>>> GetAllStudents(CancellationToken cancellationToken = default)
    {
        var students = await service.GetAllStudentAsync(cancellationToken);
        return Ok(students);
    }
    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<StudentResponseDto>> GetById(int id , CancellationToken cancellationToken = default)
    {
        var result = await service.GetStudentByIdAsync(id, cancellationToken);
        return Ok(result);
    }
    [HttpPost]
    public async Task<ActionResult<StudentResponseDto>> Create([FromBody] CreateStudentDto dto , CancellationToken cancellationToken = default)
    {
        var result = await service.RegisterStudentAsync(dto , cancellationToken);
        return HandleResult(Result<StudentResponseDto>.Ok(result))!;
    }
    [HttpPut]
    [Route("{id:int}")]
    public async Task<ActionResult<StudentResponseDto>> Update(int id, [FromBody] UpdateStudentDto dto , CancellationToken cancellationToken = default)
    {
        var result = await service.UpdateStudentAsync(id, dto , cancellationToken);
        return HandleResult(Result<StudentResponseDto>.Ok(result))!;
    }
    [HttpDelete]
    [Route("{id:int}")]
    public async Task<IActionResult> Delete(int id , CancellationToken cancellationToken = default)
    {
        var result = await service.DeleteStudentAsync(id , cancellationToken);
        if (result)
            return NoContent();
        return HandleResult(Result.Fail(
            Error.NotFound("Student.DeleteFailed", "Failed to delete Student")
        ));
    }

}
