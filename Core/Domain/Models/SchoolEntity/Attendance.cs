namespace Domain.Models.SchoolEntity;
public class Attendance : BaseEntity<int>
{
#nullable disable

    public DateTime Date { get; set; }
    public bool IsPresent { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; }
}
