using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction.Common;
using ServicesAbstraction.Contracts;
using Shared.DTOs.Auth;
using Shared.DTOs.Subject;

namespace Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Admin + "," + UserRoles.Receptionist + "," + UserRoles.Teacher)]
public class SubjectController(ISubjectService service)
    : ApiBaseController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SubjectResponseDto>>> GetAllSubject(CancellationToken cancellationToken = default)
    {
        var s = await service.GetAllSubjectAsync(cancellationToken);
        return Ok(s);
    }
    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<SubjectResponseDto>> GetById(int id , CancellationToken cancellationToken = default)
    {
        var result = await service.GetBySubjectIdAsync(id , cancellationToken);
        return Ok(result);
    }
    [HttpPost]
    public async Task<ActionResult<SubjectResponseDto>> Create([FromBody] CreateAndUpdateSubjectDto dto , CancellationToken cancellationToken = default)
    {
        var result = await service.CreateSubjectAsync(dto, cancellationToken);
        return HandleResult(Result<SubjectResponseDto>.Ok(result))!;
    }
    [HttpPut]
    [Route("{id:int}")]
    public async Task<ActionResult<SubjectResponseDto>> Update(int id, [FromBody] CreateAndUpdateSubjectDto dto , CancellationToken cancellationToken = default)
    {
        var result = await service.UpdateSubjectAsync(id, dto , cancellationToken);
        return HandleResult(Result<SubjectResponseDto>.Ok(result))!;
    }
    [HttpDelete]
    [Route("{id:int}")]
    public async Task<IActionResult> Delete(int id , CancellationToken cancellationToken = default)
    {
        var result = await service.DeleteSubjectAsync(id , cancellationToken);
        if (result)
            return NoContent();
        return HandleResult(Result.Fail(
            Error.NotFound("Subject.DeleteFailed", "Failed to delete Subject")
        ));
    }
    [HttpPost]
    [Route("{subjectId:int}/teacher/{teacherId:int}")]
    public async Task<ActionResult<bool>> AddTeacherToSubject(int subjectId, int teacherId , CancellationToken cancellationToken = default)
    {
        var result = await service.AssignTeacherAsync(subjectId, teacherId , cancellationToken);
        return HandleResult(Result<bool>.Ok(result))!;
    }
}
