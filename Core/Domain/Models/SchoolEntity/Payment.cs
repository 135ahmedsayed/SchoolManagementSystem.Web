namespace Domain.Models.SchoolEntity;
public class Payment : BaseEntity<int>
{
#nullable disable

    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public Method Method { get; set; }  // Cash, Visa, Bank
    public string Notes { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; }
}
