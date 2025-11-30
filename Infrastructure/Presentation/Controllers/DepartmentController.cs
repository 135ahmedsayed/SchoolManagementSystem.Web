using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction.Common;
using ServicesAbstraction.Contracts;
using Shared.DTOs.Auth;
using Shared.DTOs.Department;

namespace Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Admin + "," + UserRoles.Receptionist)]
public class DepartmentController(IDepartmentService service) :
    ApiBaseController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DepartmentResponseDto>>> GetAllDepartments(CancellationToken cancellationToken = default)
    {
        var departments = await service.GetAllDepartmentsAsync(cancellationToken);
        return Ok(departments);
    }
    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<DepartmentResponseDto>> GetById(int id , CancellationToken cancellationToken = default)
    {
        var result = await service.GetDepartmentByIdAsync(id ,cancellationToken);
        return Ok(result);
    }
    [HttpPost]
    public async Task<ActionResult<DepartmentResponseDto>> Create([FromBody] DepartmentRequestDto dto , CancellationToken cancellationToken = default)
    {
        var result = await service.CreateDepartmentAsync(dto, cancellationToken);
        return HandleResult(Result<DepartmentResponseDto>.Ok(result))!;
    }
    [HttpPut]
    [Route("{id:int}")]
    public async Task<ActionResult<DepartmentResponseDto>> Update(int id, [FromBody] DepartmentRequestDto dto , CancellationToken cancellationToken = default)
    {
        var result = await service.UpdateDepartmentAsync(id, dto , cancellationToken);
        return HandleResult(Result<DepartmentResponseDto>.Ok(result))!;
    }
    [HttpDelete]
    [Route("{id:int}")]
    public async Task<IActionResult> Delete(int id , CancellationToken cancellationToken = default)
    {
        var result = await service.DeleteDepartmentAsync(id, cancellationToken);
        if (result)
            return NoContent();
        return HandleResult(Result.Fail(
            Error.NotFound("Department.DeleteFailed", "Failed to delete department")
        ));
    }
}
