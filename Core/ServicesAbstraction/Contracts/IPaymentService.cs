using Shared.DTOs.Payment;

namespace ServicesAbstraction.Contracts;
//role Admin, Receptionist
public interface IPaymentService
{
    Task<PaymentResponseDto> PayAsync(PaymentRequestDto dto , CancellationToken cancellationToken = default);
    Task<IEnumerable<PaymentResponseDto>> GetByStudentIdAsync(int studentId , CancellationToken cancellationToken = default);
}
