using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction.Common;
using ServicesAbstraction.Contracts;
using Shared.DTOs.Auth;
using Shared.DTOs.Employee;

namespace Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Admin)]
public class EmployeeController(IEmployeeService service)
    : ApiBaseController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetAllDepartments(CancellationToken cancellationToken = default)
    {
        var emps = await service.GetAllEmployeesAsync(cancellationToken);
        return Ok(emps); //Done
    }
    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<EmployeeResponseDto>> GetById(int id , CancellationToken cancellationToken = default)
    {
        var result = await service.GetEmployeeByIdAsync(id, cancellationToken);
        return Ok(result); //Done
    }
    [HttpPost]
    public async Task<ActionResult<EmployeeResponseDto>> Create([FromBody] EmployeeRequestDto dto , CancellationToken cancellationToken = default)
    {
        var result = await service.CreateEmployeeAsync(dto , cancellationToken);
        return HandleResult(Result<EmployeeResponseDto>.Ok(result))!; //Done
    }
    [HttpPut]
    [Route("{id:int}")]
    public async Task<ActionResult<EmployeeResponseDto>> Update(int id, [FromBody] EmployeeRequestDto dto , CancellationToken cancellationToken = default)
    {
        var result = await service.UpdateEmployeeAsync(id, dto, cancellationToken);
        return HandleResult(Result<EmployeeResponseDto>.Ok(result))!;
    }
    [HttpDelete]
    [Route("{id:int}")]
    public async Task<IActionResult> Delete(int id , CancellationToken cancellationToken = default)
    {
        var result = await service.DeleteEmployeeAsync(id , cancellationToken);
        if (result)
            return NoContent();
        return HandleResult(Result.Fail(
            Error.NotFound("Employee.DeleteFailed", "Failed to delete Employee")
        ));
    }

}
