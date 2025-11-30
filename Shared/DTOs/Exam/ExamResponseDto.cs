namespace Shared.DTOs.Exam;
public class ExamResponseDto
{
#nullable disable
    public int Id { get; set; }
    public string ExamName { get; set; }

    public DateTime ExamDate { get; set; }
    public double TotalMark { get; set; }
}
