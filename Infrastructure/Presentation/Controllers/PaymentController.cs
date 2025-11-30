using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction.Common;
using ServicesAbstraction.Contracts;
using Shared.DTOs.Auth;
using Shared.DTOs.Payment;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Admin + UserRoles.Receptionist)]
public class PaymentController(IPaymentService service) 
    : ApiBaseController
{
    [HttpPost]
    public async Task<ActionResult<PaymentResponseDto>> ProcessPayment([FromBody] PaymentRequestDto dto , CancellationToken cancellationToken = default)
    {
        var paymentResult = await service.PayAsync(dto , cancellationToken);
        return HandleResult(Result<PaymentResponseDto>.Ok(paymentResult))!;
    }
    [HttpGet]
    [Route("student/{studentId:int}")]
    public async Task<ActionResult<IEnumerable<PaymentResponseDto>>> GetPaymentsByStudent(int studentId , CancellationToken cancellationToken = default)
    {
        var payments = await service.GetByStudentIdAsync(studentId, cancellationToken);
        return Ok(payments);
    }
}
