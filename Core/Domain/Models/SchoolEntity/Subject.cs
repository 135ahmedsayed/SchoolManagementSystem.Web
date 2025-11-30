namespace Domain.Models.SchoolEntity;

public class Subject : BaseEntity<int>
{
#nullable disable

    public string SubjectName { get; set; }
    public string Description { get; set; }

    public int GradeId { get; set; }
    public Grade Grade { get; set; }  //السنه الدراسيه
    
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; }  

    public ICollection<Schedule> Schedules { get; set; }  = [];
    public ICollection<Exam> Exams { get; set; } = [];
}
