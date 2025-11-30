namespace Shared.DTOs.Schedule;
public class CreateScheduleDto
{
#nullable disable
    public string Day { get; set; }
    public string StartTime { get; set; }
    public string EndTime { get; set; }
    public int ClassRoomId { get; set; }
    public int SubjectId { get; set; }
    public int TeacherId { get; set; }
}
