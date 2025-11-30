namespace Shared.DTOs.ExamResult;

public class ExamResultResponseDto
{
#nullable disable
    public decimal Score { get; set; }

    public int StudentId { get; set; }
    public string StudentName { get; set; }
    public int ExamId { get; set; }
    public string ExamName { get; set; }
}
