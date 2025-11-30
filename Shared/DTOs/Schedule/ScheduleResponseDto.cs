namespace Shared.DTOs.Schedule;
public class ScheduleResponseDto
{
#nullable disable
    public string Day { get; set; }

    public string StartTime { get; set; }
    public string EndTime { get; set; }

    public string ClassRoomName { get; set; }
    public string SubjectName { get; set; }
    public string TeacherName { get; set; }
}
