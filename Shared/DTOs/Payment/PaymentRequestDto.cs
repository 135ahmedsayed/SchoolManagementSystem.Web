namespace Shared.DTOs.Payment;
public class PaymentRequestDto
{
#nullable disable
    public int StudentId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Notes { get; set; }
    public string Method { get; set; }
}
