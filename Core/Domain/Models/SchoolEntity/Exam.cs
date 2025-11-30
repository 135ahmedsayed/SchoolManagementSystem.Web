namespace Domain.Models.SchoolEntity;

public class Exam : BaseEntity<int>
{
#nullable disable

    public string ExamName { get; set; }
    public DateTime ExamDate { get; set; }
    public double TotalMark { get; set; }

    public int SubjectId { get; set; }
    public Subject Subject { get; set; }
    public ICollection<ClassRoom> ClassRooms { get; set; } = [];
    public ICollection<ExamResult> Results { get; set; } = []; //درجات الطلاب
}
