using System.Diagnostics;

namespace Domain.Models.SchoolEntity;

public class ClassRoom : BaseEntity<int>
{
#nullable disable

    public string Name { get; set; }  // 1A, 2B, 3C
    public int Capacity { get; set; } // السعه الاستيعابيه
    public int GradeId { get; set; }
    public Grade Grade { get; set; }  //السنه الدراسيه
    public ICollection<Student> Students { get; set; } = [];
    public ICollection<Schedule> Schedules { get; set; } = [];
    public ICollection<Exam> Exams { get; set; } = [];
}
