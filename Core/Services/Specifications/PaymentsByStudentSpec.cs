namespace Services.Specifications;

public class PaymentsByStudentSpec : BaseSpecifications<Payment , int>
{
    public PaymentsByStudentSpec(int studentId) : base(p => p.StudentId == studentId)
    {
        AddOrderByDescending(p => p.PaymentDate);
    }
}

