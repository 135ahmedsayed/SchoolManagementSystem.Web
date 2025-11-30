namespace Domain.Models.SchoolEntity;

public class ExamResult : BaseEntity<int>
{
#nullable disable

    public decimal Score { get; set; }

    public int ExamId { get; set; }
    public Exam Exam { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; }
}
