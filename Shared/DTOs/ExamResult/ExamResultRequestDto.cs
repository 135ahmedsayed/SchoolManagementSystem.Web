namespace Shared.DTOs.ExamResult;

public class ExamResultRequestDto
{
    public decimal Score { get; set; }
    public int StudentId { get; set; }
    public int ExamId { get; set; }
}
