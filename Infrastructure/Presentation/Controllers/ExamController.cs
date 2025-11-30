using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction.Common;
using ServicesAbstraction.Contracts;
using Shared.DTOs.Auth;
using Shared.DTOs.Exam;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExamController(IExamService service) 
    : ApiBaseController
{
    [HttpGet]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Receptionist +"," + UserRoles.Teacher)]
    public async Task<ActionResult<IEnumerable<ExamResponseDto>>> GetAllExams(CancellationToken cancellationToken = default)
    {
        var exams = await service.GetAllExamAsync(cancellationToken);
        return Ok(exams);
    }
    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<ExamResponseDto>> GetExamById(int id , CancellationToken cancellationToken = default)
    {
        var exam = await service.GetByExamIdAsync(id, cancellationToken);
        return Ok(exam);
    }
    [HttpPost]
    public async Task<ActionResult<ExamResponseDto>> CreateExam([FromBody] CreateExamDto dto , CancellationToken cancellationToken = default)
    {
        var exam = await service.CreateExamAsync(dto , cancellationToken);
        return HandleResult(Result<ExamResponseDto>.Ok(exam))!;
    }
    [HttpPut]
    [Route("{id:int}")]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Receptionist)]
    public async Task<ActionResult<ExamResponseDto>> UpdateExam(int id, [FromBody] UpdateExamDto dto , CancellationToken cancellationToken = default)
    {
        var exam = await service.UpdateExamAsync(id, dto, cancellationToken);
        return HandleResult(Result<ExamResponseDto>.Ok(exam))!;
    }
    [HttpDelete]
    [Route("{id:int}")]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Receptionist)]
    public async Task<IActionResult> DeleteExam(int id , CancellationToken cancellationToken = default)
    {
        var result = await service.DeleteExamAsync(id, cancellationToken);
        if (result)
            return NoContent();
        return HandleResult(Result.Fail(
            Error.NotFound("Exam.DeleteFailed", "Failed to delete exam")
        ));
    }
    [HttpPost]
    [Route("{examId:int}/assign-to-class/{classId:int}")]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Receptionist)]
    public async Task<IActionResult> AssignExamToClass(int examId, int classId , CancellationToken cancellationToken = default)
    {
        var result = await service.AssignToClassAsync(examId, classId , cancellationToken);
        if (result)
            return NoContent();
        return HandleResult(Result.Fail(
            Error.Validation("Exam.AssignToClassFailed", "Failed to assign exam to class")
        ));
    }
}
