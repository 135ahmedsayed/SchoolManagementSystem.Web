

using Services.Specifications;
using Shared.DTOs.Payment;

namespace Services.ServicesImplement;
public class PaymentService(IUnitOfWork unitOfWork , IMapper mapper) : IPaymentService
{
    
    public async Task<PaymentResponseDto> PayAsync(PaymentRequestDto dto, CancellationToken cancellationToken = default)
    {
        var payment = mapper.Map<Payment>(dto);
        if (payment == null)
           return null!;
        await unitOfWork.GetRepository<Payment, int>().AddAsync(payment);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<PaymentResponseDto>(payment);
    }
    public async Task<IEnumerable<PaymentResponseDto>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var spec = new PaymentsByStudentSpec(studentId);
        var list = await unitOfWork.GetRepository<Payment, int>().GetAllAsync(spec , cancellationToken);
        return list is null ? throw new PaymentNotFoundException(studentId) : mapper.Map<IEnumerable<PaymentResponseDto>>(list);
    }

    
}
