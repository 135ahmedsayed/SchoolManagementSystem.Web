using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction.Common;
using ServicesAbstraction.Contracts;
using Shared.DTOs.Auth;
using Shared.DTOs.ExamResult;

namespace Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ExamResultController(IExamResultService service)
    : ApiBaseController
{
    [HttpGet]
    [Route("student/{studentId:int}/average")]
    public async Task<ActionResult<decimal>> GetStudentAverage(int studentId , CancellationToken cancellationToken = default)
    {
        var average = await service.CalculateStudentAverageAsync(studentId, cancellationToken);
        return Ok(average);
    }
    [HttpGet]
    [Route("student/{studentId:int}")]
    public async Task<ActionResult<IEnumerable<ExamResultResponseDto>>> GetExamResultsByStudent(int studentId , CancellationToken cancellationToken = default)
    {
        var results = await service.GetExamResultByStudentAsync(studentId , cancellationToken);
        return Ok(results);
    }
    [HttpPost]
    [Route("add")]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Receptionist + "," + UserRoles.Teacher)]
    public async Task<ActionResult<ExamResultResponseDto>> AddExamResult([FromBody] ExamResultRequestDto dto , CancellationToken cancellationToken = default)
    {
        var result = await service.AddAsync(dto , cancellationToken);
        return HandleResult(Result<ExamResultResponseDto>.Ok(result))!;
    }
}
