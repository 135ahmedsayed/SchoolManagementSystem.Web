namespace Shared.DTOs.Exam;
public class CreateExamDto
{
#nullable disable
    public string ExamName { get; set; }
    public DateTime ExamDate { get; set; }
    public double TotalMark { get; set; }

    public int SubjectId { get; set; }
}
