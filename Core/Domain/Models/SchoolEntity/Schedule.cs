namespace Domain.Models.SchoolEntity;

public class Schedule : BaseEntity<int>
{
#nullable disable
    public DayOfWeek Day { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }


    public int ClassRoomId { get; set; }
    public ClassRoom ClassRoom { get; set; }
    public int SubjectId { get; set; }
    public Subject Subject { get; set; }
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; }
}
